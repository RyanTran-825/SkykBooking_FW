using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightBookingWeb.Models
{
    public class UserVoucher
    {
        [Key]
        public int ID { get; set; }

        public string UserID { get; set; }
        public int VoucherID { get; set; }

        public bool IsUsed { get; set; } 

        [ForeignKey("UserID")]
        public virtual ApplicationUser User { get; set; }

        [ForeignKey("VoucherID")]
        public virtual Voucher Voucher { get; set; }
    }
}