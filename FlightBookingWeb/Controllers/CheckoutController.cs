using FlightBookingWeb.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace FlightBookingWeb.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        [HttpPost]
        public ActionResult Index(string selectedIds)
        {
            if (string.IsNullOrEmpty(selectedIds)) return RedirectToAction("Index", "Cart");

            var ids = selectedIds.Split(',').Select(int.Parse).ToList();

            var selectedTickets = db.BookingDetails
                .Include(d => d.Flight.Airline)
                .Include(d => d.Flight.DepartureAirport)
                .Include(d => d.Flight.ArrivalAirport)
                .Where(d => ids.Contains(d.BookingDetailID) && !d.IsPaid)
                .ToList();

            if (!selectedTickets.Any()) return RedirectToAction("Index", "Cart");

            decimal subTotal = selectedTickets.Sum(x => (decimal)x.UnitPrice * x.Quantity);

            var userId = User.Identity.GetUserId();
            var mySavedVouchers = db.UserVouchers
                .Where(uv => uv.UserID == userId
                             && !uv.IsUsed 
                             && uv.Voucher.IsActive 
                             && uv.Voucher.ExpiryDate >= DateTime.Now) 
                .Select(uv => uv.Voucher)
                .ToList();

            var usableVouchers = mySavedVouchers
                 .Where(v => v.MinOrderAmount <= subTotal)
                 .ToList();

            ViewBag.VoucherList = new SelectList(usableVouchers, "Code", "Description");

            var model = new CheckoutViewModel
            {
                SelectedTickets = selectedTickets,
                SelectedIds = selectedIds,
                SubTotal = subTotal,
                FinalTotal = subTotal,
                Discount = 0
            };

            return View(model);
        }

        [HttpPost]
        public JsonResult ApplyVoucher(string code, decimal subTotal)
        {
            var userId = User.Identity.GetUserId();
            var userVoucher = db.UserVouchers
                .FirstOrDefault(uv => uv.UserID == userId && uv.Voucher.Code == code && !uv.IsUsed);

            if (userVoucher == null || !userVoucher.Voucher.IsActive || userVoucher.Voucher.ExpiryDate < DateTime.Now)
            {
                return Json(new { success = false, message = "Mã không hợp lệ hoặc đã hết hạn!" });
            }

            var voucher = userVoucher.Voucher;

            if (subTotal < voucher.MinOrderAmount)
            {
                return Json(new { success = false, message = "Chưa đủ điều kiện áp dụng mã này." });
            }

            decimal discount = 0;
            if (voucher.IsPercentage)
            {
                discount = (subTotal * (decimal)voucher.DiscountValue) / 100;
                if (voucher.MaxDiscountAmount > 0 && discount > voucher.MaxDiscountAmount)
                {
                    discount = voucher.MaxDiscountAmount;
                }
            }
            else
            {
                discount = (decimal)voucher.DiscountValue;
            }

            decimal newTotal = subTotal - discount;
            if (newTotal < 0) newTotal = 0;

            return Json(new
            {
                success = true,
                discount = discount.ToString("N0"),
                newTotal = newTotal.ToString("N0"),
                message = "Áp dụng mã thành công!"
            });
        }

        [HttpPost]
        public ActionResult Confirm(string paymentMethod, string selectedIds, string voucherCode)
        {
            if (string.IsNullOrEmpty(selectedIds)) return RedirectToAction("Index", "Cart");

            var ids = selectedIds.Split(',').Select(int.Parse).ToList();

            var bookingDetails = db.BookingDetails
                                   .Include(d => d.Flight)
                                   .Where(x => ids.Contains(x.BookingDetailID))
                                   .ToList();

            if (!bookingDetails.Any()) return RedirectToAction("Index", "Cart");

            decimal subTotal = bookingDetails.Sum(x => (decimal)x.UnitPrice * x.Quantity);
            decimal finalTotal = subTotal;

            var userId = User.Identity.GetUserId();
            UserVoucher userVoucherInfo = null;

            if (!string.IsNullOrEmpty(voucherCode))
            {
                userVoucherInfo = db.UserVouchers
                    .Include(uv => uv.Voucher)
                    .FirstOrDefault(uv => uv.UserID == userId && uv.Voucher.Code == voucherCode && !uv.IsUsed);

                if (userVoucherInfo != null)
                {
                    var v = userVoucherInfo.Voucher;

                    if (v.Quantity > 0)
                    {
                        decimal discount = 0;
                        if (v.IsPercentage)
                        {
                            discount = (subTotal * (decimal)v.DiscountValue) / 100;
                            if (v.MaxDiscountAmount > 0 && discount > v.MaxDiscountAmount) discount = v.MaxDiscountAmount;
                        }
                        else
                        {
                            discount = (decimal)v.DiscountValue;
                        }

                        finalTotal = subTotal - discount;
                        if (finalTotal < 0) finalTotal = 0;


                        userVoucherInfo.IsUsed = true;

                        v.Quantity = v.Quantity - 1;
                    }
                }
            }

            var newBooking = new Booking
            {
                UserID = userId,
                BookingDate = DateTime.Now,
                Status = "Paid",
                TotalPrice = (float)finalTotal
            };
            db.Bookings.Add(newBooking);
            db.SaveChanges();

            foreach (var detail in bookingDetails)
            {
                detail.IsPaid = true;
                detail.BookingID = newBooking.BookingID;

                var flight = db.Flights.Find(detail.FlightID);
                if (flight != null) flight.AvailableSeats -= detail.Quantity;
            }

            var notif = new Notification
            {
                UserID = userId,
                Title = "Đặt vé thành công!",
                Message = "Đơn hàng #" + newBooking.BookingID + " đã được thanh toán. Chúc bạn có chuyến bay vui vẻ!",
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            db.Notifications.Add(notif);
            db.SaveChanges(); 


            return RedirectToAction("Success", new { id = newBooking.BookingID });
        }

        public ActionResult Success(int id)
        {
            var booking = db.Bookings.Find(id);
            if (booking == null) return RedirectToAction("Index", "Home");
            return View(booking);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}