using ERPLoginSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ERPLoginSystem.Controllers
{
    public class TimetableController : Controller
    {
        public ActionResult Index()
        {
            var timetable = new List<TimetableModel>
            {
                new TimetableModel { Id = 1, Day = "Monday", Subject = "RPA", Time = "9:00 AM - 10:00 AM" },
                new TimetableModel { Id = 2, Day = "Tuesday", Subject = "AWT", Time = "10:00 AM - 11:00 AM" },
                new TimetableModel { Id = 3, Day = "Wednesday", Subject = "AI/ML", Time = "11:00 AM - 12:00 PM" },
                new TimetableModel { Id = 4, Day = "Thursday", Subject = "Research Methodology", Time = "1:00 PM - 2:00 PM" },
                new TimetableModel { Id = 5, Day = "Friday", Subject = "MIS", Time = "2:00 PM - 3:00 PM" }
            };

            return View(timetable);
        }
    }
    }