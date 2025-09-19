using ERPLoginSystem.Models;
using System;
using System.IO;
using System.Web;
using System.Web.Mvc;
using ERPLoginSystem.Models; // Replace with your namespace

namespace YourProject.Controllers
{
    public class ProfileController : Controller
    {
        public ActionResult Index()
        {
            var studentProfile = new ProfileModel
            {
                FullName = "John Doe",
                Email = "johndoe@example.com",
                Phone = "+91 9876543210",
                Course = "B.Sc Computer Science",
                ProfileImage = "/images/student.jpg" // Ensure this image exists
            };

            return View(studentProfile);
        }

        public ActionResult Edit()
        {
            var studentProfile = new ProfileModel
            {
                FullName = "John Doe",
                Email = "johndoe@example.com",
                Phone = "+91 9876543210",
                Course = "B.Sc Computer Science"
            };

            return View(studentProfile);
        }

        [HttpPost]
        public ActionResult Edit(ProfileModel model)
        {
            if (ModelState.IsValid)
            {
                // Here, you would typically save data to the database
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        public ActionResult UploadProfilePicture(HttpPostedFileBase profilePicture)
        {
            if (profilePicture != null && profilePicture.ContentLength > 0)
            {
                string fileName = Path.GetFileName(profilePicture.FileName);
                string path = Path.Combine(Server.MapPath("~/images/"), fileName);
                profilePicture.SaveAs(path);

                // Redirect to Profile Page with updated image
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }
    }
}
