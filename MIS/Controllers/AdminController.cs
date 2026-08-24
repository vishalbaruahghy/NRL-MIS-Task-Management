using System;
using System.Web.Mvc;
using MIS.Repository;
using MIS.Models;

namespace MIS.Controllers
{
    public class AdminController : Controller
    {
        MISRepository repo = new MISRepository();

        //========================================
        // ADMIN DASHBOARD
        //========================================
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            DashboardModel model = repo.GetDashboardCounts();

            int userId = Convert.ToInt32(Session["UserID"]);
            ViewBag.AdminName = repo.GetAdminName(userId);

            return View(model);
        }

        //========================================
        // SUBMITTED TASKS
        //========================================
        public ActionResult SubmittedTasks()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var model = repo.GetSubmittedTasks();

            return View(model);
        }

        //========================================
        // VIEW SUBMISSION
        //========================================
        public ActionResult ViewSubmission(int employeeId, int misWorkId)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var model = repo.GetSubmissionDetails(employeeId, misWorkId);

            if (model == null || string.IsNullOrEmpty(model.EmployeeName))
            {
                TempData["Error"] = "Submission not found.";
                return RedirectToAction("SubmittedTasks");
            }

            return View(model);
        }
    }
}