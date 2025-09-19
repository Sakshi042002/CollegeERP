using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ERPLoginSystem.Models
{
    public class LibraryModel
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; }
    }
}