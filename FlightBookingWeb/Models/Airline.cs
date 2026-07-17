using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FlightBookingWeb.Models
{
	public class Airline
	{
        [Key]
        public int AirlineID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập {0}.")]
        [StringLength(100)]
        [Display(Name = "Tên hãng bay")]
        public string AirlineName { get; set; }

        [Display(Name = "Link Logo")]
        public string LogoUrl { get; set; }
    }
}