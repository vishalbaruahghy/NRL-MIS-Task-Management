using System.Web.Mvc;

namespace MIS.Controllers
{
    public class EmployeeController : Controller
    {
        // Employee List
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // Add Employee Form
        public ActionResult Create()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }
    }
}