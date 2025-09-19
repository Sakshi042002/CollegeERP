using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ERPLoginSystem.Models
{
    public class ProfileModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Course { get; set; }
        public string ProfileImage { get; set; } // Path to the image
    }

}