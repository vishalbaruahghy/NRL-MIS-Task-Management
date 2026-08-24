using System.Web.Mvc;
using MIS.Models;
using MIS.Repository;

namespace MIS.Controllers
{
    public class LoginController : Controller
    {
        MISRepository repo = new MISRepository();

        // GET: Login
        public ActionResult Index()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public ActionResult Login(UserMaster user)
        {
            UserMaster obj = repo.Login(user);

            if (obj != null)
            {
                Session["UserID"] = obj.UserID;
                Session["Username"] = obj.Username;
                Session["UserType"] = obj.UserType;

                // Store EmployeeID in Session
                Session["EmployeeID"] = repo.GetEmployeeID(obj.UserID);

                if (obj.UserType == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else if (obj.UserType == "Employee")
                {
                    return RedirectToAction("Dashboard", "EmployeePortal");
                }
            }

            ViewBag.Message = "Invalid Username or Password.";

            return View("Index");
        }

        // Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Index");
        }
    }
}