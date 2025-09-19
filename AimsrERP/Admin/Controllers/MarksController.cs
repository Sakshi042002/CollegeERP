using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ERPLoginSystem.Models; // 🔹 Make sure this is added!

namespace ERPLoginSystem.Controllers
{
    public class MarksController : Controller
    {
        public ActionResult Index()
        {
            var studentMarks = new List<MarksModel>
            {
                new MarksModel { Subject = "Mathematics", ObtainedMarks = 85, MaxMarks = 100 },
                new MarksModel { Subject = "Science", ObtainedMarks = 78, MaxMarks = 100 },
                new MarksModel { Subject = "English", ObtainedMarks = 90, MaxMarks = 100 },
                new MarksModel { Subject = "Computer Science", ObtainedMarks = 95, MaxMarks = 100 }
            };

            return View(studentMarks);
        }
    }
}
