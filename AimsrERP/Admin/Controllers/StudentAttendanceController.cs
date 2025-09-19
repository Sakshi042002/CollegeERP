using System.Collections.Generic;
using System.Web.Mvc;
using ERPLoginSystem.Models;

namespace ERPLoginSystem.Controllers
{
    public class StudentAttendanceController : Controller
    {
        // Sample data (This should come from the database)
        public ActionResult Index()
        {
            List<AttendanceModel> attendanceList = new List<AttendanceModel>
            {
                new AttendanceModel { Id = 1, StudentName = "John Doe", Date = System.DateTime.Now, IsPresent = true },
                new AttendanceModel { Id = 2, StudentName = "Jane Smith", Date = System.DateTime.Now, IsPresent = false }
            };

            return View(attendanceList);
        }
    }
}
