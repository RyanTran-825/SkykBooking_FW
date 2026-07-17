using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FlightBookingWeb.Models
{
	public class Booking
	{
        [Key]
        public int BookingID { get; set; }

        [Required]
        [Display(Name = "Người dùng")]
        public string UserID { get; set; }

        [Display(Name = "Ngày đặt")]
        public DateTime BookingDate { get; set; }

        [Column(TypeName = "float")]
        [Display(Name = "Tổng tiền")]
        public float TotalPrice { get; set; }

        [StringLength(50)]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; }

        [ForeignKey("UserID")]
        public virtual ApplicationUser User { get; set; }
        public virtual ICollection<BookingDetail> BookingDetails { get; set; }
    }
}