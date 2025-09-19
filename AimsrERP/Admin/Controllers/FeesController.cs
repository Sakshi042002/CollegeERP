using ERPLoginSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ERPLoginSystem.Controllers
{
    public class FeesController : Controller
    {
        private static List<FeesModel> feesList = new List<FeesModel>
        {
            new FeesModel { Id = 1, StudentName = "John Doe", EnrollmentNumber = "12345", AmountPaid = 5000, TotalFees = 10000, PaymentDate = System.DateTime.Now },
            new FeesModel { Id = 2, StudentName = "Jane Smith", EnrollmentNumber = "67890", AmountPaid = 8000, TotalFees = 10000, PaymentDate = System.DateTime.Now }
        };

        // GET: Fees
        public ActionResult Index()
        {
            return View(feesList);
        }
    }
}