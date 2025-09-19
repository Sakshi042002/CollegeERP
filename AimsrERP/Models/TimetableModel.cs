using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ERPLoginSystem.Models
{
    public class TimetableModel
    {
        public int Id { get; set; }
        public string Day { get; set; }
        public string Subject { get; set; }
        public string Time { get; set; }
    }
}