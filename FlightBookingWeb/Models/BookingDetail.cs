using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightBookingWeb.Models
{
	public class BookingDetail
	{
        [Key]
        public int BookingDetailID { get; set; }

        public int BookingID { get; set; }
        public int FlightID { get; set; }

        public int Quantity { get; set; }

        public float UnitPrice { get; set; }
        public bool IsPaid { get; set; } = false;
        public virtual Booking Booking { get; set; }
        public virtual Flight Flight { get; set; }
    }
}