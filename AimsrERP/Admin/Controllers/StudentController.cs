using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ERPLoginSystem.Controllers
{
    public class StudentController : Controller
    {
        // Student Dashboard
        public ActionResult Dashboard()
        {
            return View();
        }

        // Attendance Section
        public ActionResult Attendance()
        {
            return View();
        }

        // Timetable Section
        public ActionResult Timetable()
        {
            return View();
        }

        // Subjects Section
        public ActionResult Subjects()
        {
            return View();
        }
    }
}