using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightBookingWeb.Models
{
    public class Voucher
    {
        [Key]
        public int VoucherID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Mã Voucher.")]
        [StringLength(20)]
        [Display(Name = "Mã giảm giá")]
        public string Code { get; set; } 

        [Required(ErrorMessage = "Vui lòng nhập mô tả.")]
        [Display(Name = "Mô tả")]
        public string Description { get; set; } 

        [Required]
        [Display(Name = "Giá trị giảm")]
        public int DiscountValue { get; set; } 

        [Required]
        [Display(Name = "Loại giảm giá")]
        public bool IsPercentage { get; set; } 

        [Display(Name = "Đơn tối thiểu")]
        public decimal MinOrderAmount { get; set; } 

        [Display(Name = "Giảm tối đa")]
        public decimal MaxDiscountAmount { get; set; } 

        [Required]
        [Display(Name = "Ngày hết hạn")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        [Display(Name = "Số lượng")]
        public int Quantity { get; set; } 

        public bool IsActive { get; set; } 

        public virtual ICollection<UserVoucher> UserVouchers { get; set; }
    }
}