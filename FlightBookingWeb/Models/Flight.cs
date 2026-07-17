using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FlightBookingWeb.Models
{
	public class Flight
	{
        [Key]
        public int FlightID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập {0}.")]
        [StringLength(20)]
        [Display(Name = "Số hiệu chuyến bay")]
        public string FlightNumber { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn {0}.")]
        [Display(Name = "Sân bay đi")]
        public int DepartureAirportID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn {0}.")]
        [Display(Name = "Sân bay đến")]
        public int ArrivalAirportID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn {0}.")]
        [Display(Name = "Hãng bay")]
        public int AirlineID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn {0}.")]
        [Display(Name = "Giờ khởi hành")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? DepartureTime { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn {0}.")]
        [Display(Name = "Giờ hạ cánh")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? ArrivalTime { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập {0}.")]
        [Column(TypeName = "float")]
        [Display(Name = "Giá vé")]
        public float Price { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập {0}.")]
        [Display(Name = "Số ghế trống")]
        public int AvailableSeats { get; set; }

        [Display(Name = "Đường dẫn ảnh")]
        public string ImageUrl { get; set; }
        [Display(Name = "Khuyến mãi")]
        public string Promotion { get; set; }

        [ForeignKey("DepartureAirportID")]
        public virtual Airport DepartureAirport { get; set; }

        [ForeignKey("ArrivalAirportID")]
        public virtual Airport ArrivalAirport { get; set; }

        [ForeignKey("AirlineID")]
        public virtual Airline Airline { get; set; }
    }
}