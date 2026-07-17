using System;
using System.ComponentModel.DataAnnotations;

namespace FlightBookingWeb.Models
{
    public class Notification
    {
        [Key]
        public int NotificationID { get; set; }

        public string UserID { get; set; } 
        public string Title { get; set; }  
        public string Message { get; set; } 
        public DateTime CreatedAt { get; set; } 
        public bool IsRead { get; set; } 
        public virtual ApplicationUser User { get; set; }
    }
}