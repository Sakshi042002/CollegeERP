using System.Web.Mvc;

namespace ERPLoginSystem.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Dashboard()
        {
            if (Session["User"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }
    }
}
