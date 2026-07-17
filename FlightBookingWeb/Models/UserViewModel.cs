using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace FlightBookingWeb.Models
{
	public class UserViewModel
	{
        public string Id { get; set; }
        public string Email { get; set; }

        [Display(Name = "Tên đăng nhập")]
        public string UserName { get; set; }

        [Display(Name = "Quyền")]
        public string RoleName { get; set; }
    }
}