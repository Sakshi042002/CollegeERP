using ERPLoginSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ERPLoginSystem.Controllers
{
    public class LibraryController : Controller
    {
        public ActionResult Index()
        {
            var books = new List<LibraryModel>
            {
                new LibraryModel { BookID = 1, Title = "Introduction to C#", Author = "John Doe", IsAvailable = true },
                new LibraryModel { BookID = 2, Title = "ASP.NET MVC Guide", Author = "Jane Smith", IsAvailable = false },
                new LibraryModel { BookID = 3, Title = "Database Management", Author = "Michael Johnson", IsAvailable = true }
            };

            return View(books);
        }
    }
}