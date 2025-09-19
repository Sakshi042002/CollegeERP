using System;
using System.Web.Mvc;

namespace ERPLoginSystem.Controllers
{
    public class AccountController : Controller
    {
        public object Session { get; private set; }

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        private ActionResult View()
        {
            throw new NotImplementedException();
        }

        // POST: Account/Login
        [HttpPost]
        public ActionResult Login(string Username, string Password)
        {
            if (Username == "admin" && Password == "password") // Temporary authentication
            {
                Session["User"] = Username;
                return RedirectToAction("Dashboard", "Home");
            }
            else if (Username == "user" && Password == "user")
            {
                Session["UserRole"] = "Student";
                return RedirectToAction("Dashboard", "Student");
            }
            else
            {
                ViewBag.Error = "Invalid login credentials!";
                return View();
            }

        }

        private ActionResult RedirectToAction(string v1, string v2)
        {
            throw new NotImplementedException();
        }

        // Logout Function
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
