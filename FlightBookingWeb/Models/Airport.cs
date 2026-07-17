using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FlightBookingWeb.Models
{
	public class Airport
	{
        [Key]
        public int AirportID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập {0}.")]
        [StringLength(100)]
        [Display(Name = "Tên sân bay")]
        public string AirportName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập {0}.")]
        [StringLength(100)]
        [Display(Name = "Thành phố")]   
        public string City { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập {0}.")]
        [StringLength(3)]
        [Display(Name = "Mã IATA")]
        public string IataCode { get; set; }
    }
}