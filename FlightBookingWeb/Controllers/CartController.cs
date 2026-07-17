using FlightBookingWeb.Models;
using Microsoft.AspNet.Identity; 
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Collections.Generic;


namespace FlightBookingWeb.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        private Booking GetCart()
        {
            var userId = User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
                return null;

            var cart = db.Bookings
                         .Include(b => b.BookingDetails.Select(d => d.Flight.Airline))
                         .Include(b => b.BookingDetails.Select(d => d.Flight.DepartureAirport))
                         .Include(b => b.BookingDetails.Select(d => d.Flight.ArrivalAirport))
                         .FirstOrDefault(b => b.UserID == userId && b.Status == "Cart");

            if (cart == null)
            {
                cart = new Booking
                {
                    UserID = userId,
                    Status = "Cart",
                    BookingDate = DateTime.Now,
                    BookingDetails = new List<BookingDetail>()
                };
                db.Bookings.Add(cart);
                db.SaveChanges();
            }

            // Load lại các vé chưa thanh toán
            cart.BookingDetails = db.BookingDetails
                                    .Include(d => d.Flight.Airline)
                                    .Include(d => d.Flight.DepartureAirport)
                                    .Include(d => d.Flight.ArrivalAirport)
                                    .Where(d => d.BookingID == cart.BookingID && !d.IsPaid)
                                    .ToList();

            return cart;
        }
        // CartController.cs
        [HttpGet]
        public JsonResult GetCartCount()
        {
            int cartCount = 0;

            if (Request.IsAuthenticated)
            {
                var userId = User.Identity.GetUserId();
                var cart = db.Bookings
                             .Include(b => b.BookingDetails)
                             .FirstOrDefault(b => b.UserID == userId && b.Status == "Cart");

                if (cart != null)
                {
                    cartCount = cart.BookingDetails
                                    .Where(d => !d.IsPaid) // Chỉ tính vé chưa thanh toán
                                    .Sum(d => d.Quantity);
                }
            }

            return Json(new { cartCount = cartCount }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Index()
        {
            if (!Request.IsAuthenticated)
            {
                TempData["LoginErrorMessage"] = "Đăng nhập để xem giỏ hàng";
                return RedirectToAction("Login", "Account", new { returnUrl = Request.Url.PathAndQuery });
            }

            var cart = GetCart();
            return View(cart);
        }

        // POST: /Cart/AddToCart 
        [HttpPost]
        public JsonResult AddToCart(int flightId, int quantity)
        {
            if (!Request.IsAuthenticated)
            {
                return Json(new { success = false, message = "Đăng nhập trước khi thêm giỏ hàng", redirectToLogin = true });
            }

            var flight = db.Flights.Find(flightId);
            if (flight == null)
            {
                return Json(new { success = false, message = "Không tìm thấy chuyến bay." });
            }

            decimal finalPrice = (decimal)flight.Price;
            int promoPercent = 0;

            if (!string.IsNullOrEmpty(flight.Promotion))
            {
                var match = System.Text.RegularExpressions.Regex.Match(flight.Promotion, @"\d+");
                promoPercent = match.Success ? int.Parse(match.Value) : 0;
            }

            if (promoPercent > 0)
            {
                finalPrice = (decimal)flight.Price * (100 - promoPercent) / 100;
            }

            var userId = User.Identity.GetUserId();
            var cart = db.Bookings
                         .Include(b => b.BookingDetails)
                         .FirstOrDefault(b => b.UserID == userId && b.Status == "Cart");

            if (cart == null)
            {
                cart = new Booking
                {
                    UserID = userId,
                    Status = "Cart",
                    BookingDate = DateTime.Now,
                    BookingDetails = new List<BookingDetail>()
                };
                db.Bookings.Add(cart);
                db.SaveChanges();
            }

            var existingItem = cart.BookingDetails.FirstOrDefault(d => d.FlightID == flightId && !d.IsPaid);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UnitPrice = (float)finalPrice;
            }
            else
            {
                var newItem = new BookingDetail
                {
                    BookingID = cart.BookingID,
                    FlightID = flightId,
                    Quantity = quantity,
                    UnitPrice = (float)finalPrice
                };
                db.BookingDetails.Add(newItem);
            }

            cart.TotalPrice = cart.BookingDetails
                                  .Where(d => !d.IsPaid)
                                  .Sum(d => d.UnitPrice * d.Quantity);

            db.SaveChanges();

            int cartCount = cart.BookingDetails
                                .Where(d => !d.IsPaid)
                                .Sum(d => d.Quantity);

            return Json(new { success = true, message = "Đã thêm vào giỏ hàng!", cartCount = cartCount });
        }
        // POST: /Cart/RemoveFromCart 
        [HttpPost]
        public ActionResult RemoveFromCart(int detailId)
        {
            var detailItem = db.BookingDetails
                               .Include(d => d.Booking)
                               .FirstOrDefault(d => d.BookingDetailID == detailId);

            if (detailItem == null)
                return RedirectToAction("Index");

            db.BookingDetails.Remove(detailItem);
            db.SaveChanges();

            var userId = User.Identity.GetUserId();
            var cart = db.Bookings
                         .Include(b => b.BookingDetails)
                         .FirstOrDefault(b => b.UserID == userId && b.Status == "Cart");

            if (cart != null)
            {
                cart.TotalPrice = cart.BookingDetails
                                      .Where(d => !d.IsPaid)
                                      .Sum(d => d.UnitPrice * d.Quantity);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [ChildActionOnly]
        public ActionResult CartIcon()
        {
            int cartCount = 0;
            if (Request.IsAuthenticated)
            {
                var userId = User.Identity.GetUserId();
                var cart = db.Bookings
                             .Include(b => b.BookingDetails)
                             .FirstOrDefault(b => b.UserID == userId && b.Status == "Cart");

                if (cart != null)
                {
                    cartCount = cart.BookingDetails
                                    .Where(d => !d.IsPaid)
                                    .Sum(d => d.Quantity);
                }
            }
            ViewBag.CartCount = cartCount;
            return PartialView("_CartIconPartial");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        // Tăng/Giảm số lượng bằng AJAX
        [HttpPost]
        public JsonResult UpdateQuantity(int detailId, int newQuantity)
        {
            if (!Request.IsAuthenticated)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập lại." });
            }

            var detailItem = db.BookingDetails
                               .Include(d => d.Flight) 
                               .FirstOrDefault(d => d.BookingDetailID == detailId);

            if (detailItem == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm." });
            }

            bool itemDeleted = false;

            if (newQuantity <= 0)
            {
                db.BookingDetails.Remove(detailItem);
                itemDeleted = true;
            }
            else
            {
                detailItem.Quantity = newQuantity;
            }

            db.SaveChanges();

            var userId = User.Identity.GetUserId();
            var cart = db.Bookings
                         .Include(b => b.BookingDetails)
                         .FirstOrDefault(b => b.UserID == userId && b.Status == "Cart");

            cart.TotalPrice = cart.BookingDetails
                      .Where(d => !d.IsPaid)
                      .Sum(d => d.UnitPrice * d.Quantity);
            db.SaveChanges();

            int cartCount = cart.BookingDetails
                    .Where(d => !d.IsPaid)
                    .Sum(d => d.Quantity);

            return Json(new
            {
                success = true,
                deleted = itemDeleted,
                newQuantity = detailItem.Quantity,
                itemTotalPrice = (detailItem.UnitPrice * detailItem.Quantity).ToString("N0"),
                cartTotalPrice = cart.TotalPrice.ToString("N0"),
                cartCount = cartCount
            });
        }
    }
}