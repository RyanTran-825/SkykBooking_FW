using System;
using System.Linq;
using System.Web.Mvc;
using FlightBookingWeb.Models;
using Microsoft.AspNet.Identity;

namespace FlightBookingWeb.Controllers
{
    [Authorize]
    public class VoucherController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult MyVouchers()
        {
            var userId = User.Identity.GetUserId();
            var myVouchers = db.UserVouchers
                .Where(uv => uv.UserID == userId)
                .Select(uv => uv.Voucher)
                .ToList();

            return View(myVouchers);
        }

        [HttpPost]
        public JsonResult SaveVoucher(string code)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để lưu Voucher!" });
            }

            var userId = User.Identity.GetUserId();
            var voucher = db.Vouchers.FirstOrDefault(v => v.Code == code && v.IsActive);

            if (voucher == null)
            {
                return Json(new { success = false, message = "Voucher không tồn tại!" });
            }

            bool exists = db.UserVouchers.Any(uv => uv.UserID == userId && uv.VoucherID == voucher.VoucherID);
            if (exists)
            {
                return Json(new { success = false, message = "Bạn đã lưu voucher này rồi!" });
            }

            var userVoucher = new UserVoucher
            {
                UserID = userId,
                VoucherID = voucher.VoucherID,
                IsUsed = false
            };

            db.UserVouchers.Add(userVoucher);
            db.SaveChanges();

            return Json(new { success = true, message = "Lưu Voucher thành công!" });
        }
        // POST: /Voucher/RemoveVoucher
        [HttpPost]
        public JsonResult RemoveVoucher(string code)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập!" });
            }

            var userId = User.Identity.GetUserId();

            var userVoucher = db.UserVouchers
                .FirstOrDefault(uv => uv.UserID == userId && uv.Voucher.Code == code);

            if (userVoucher != null)
            {
                db.UserVouchers.Remove(userVoucher);
                db.SaveChanges();
                return Json(new { success = true, message = "Đã xóa voucher thành công!" });
            }

            return Json(new { success = false, message = "Không tìm thấy voucher hoặc lỗi hệ thống." });
        }
    }
}