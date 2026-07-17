using System.Collections.Generic;

namespace FlightBookingWeb.Models
{
    public class CheckoutViewModel
    {
        public List<BookingDetail> SelectedTickets { get; set; }
        public string SelectedIds { get; set; } 

        public decimal SubTotal { get; set; }   
        public decimal Discount { get; set; }  
        public decimal FinalTotal { get; set; } 
    }
}