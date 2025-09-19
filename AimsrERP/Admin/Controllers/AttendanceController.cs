using ERPLoginSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ERPLoginSystem.Controllers
{
    public class AttendanceController : Controller
    {
        private static List<AttendanceModel> attendanceList = new List<AttendanceModel>
        {
            new AttendanceModel { Id = 1, StudentName = "John Doe", EnrollmentNumber = "12345", Date = DateTime.Now, IsPresent = true },
            new AttendanceModel { Id = 2, StudentName = "Jane Smith", EnrollmentNumber = "67890", Date = DateTime.Now, IsPresent = false }
        };

        // GET: Attendance
        public ActionResult Index()
        {
            return View(attendanceList);
        }

        private ActionResult View(List<AttendanceModel> attendanceList)
        {
            throw new NotImplementedException();
        }
    }
}