using MIS.Models;
using MIS.Repository;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using System.Linq;

namespace MIS.Controllers
{
    public class EmployeePortalController : Controller
    {
        MISRepository repo = new MISRepository();

        //========================================
        // EMPLOYEE DASHBOARD
        //========================================
        public ActionResult Dashboard()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            int employeeId = (int)Session["EmployeeID"];

            EmployeeDashboardModel model =
                repo.GetEmployeeDashboard(employeeId);

            return View(model);
        }

        //========================================
        // TASK HISTORY
        //========================================
        public ActionResult TaskHistory()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            int employeeId = (int)Session["EmployeeID"];

            var model = repo.GetTaskHistory(employeeId);

            return View(model);
        }
        //========================================
        // MY TASKS (GET)
        //========================================
        public ActionResult MyTasks()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            int employeeId = (int)Session["EmployeeID"];

            EmployeeTaskViewModel model =
                repo.GetEmployeeTasks(employeeId);

            ViewBag.IsSubmitted = repo.IsAlreadySubmitted(employeeId);

            return View(model);
        }

        //========================================
        // MY TASKS (POST)
        //========================================
        [HttpPost]
        public ActionResult MyTasks(EmployeeTaskViewModel model, string action)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            int employeeId = (int)Session["EmployeeID"];

            if (repo.IsAlreadySubmitted(employeeId))
            {
                TempData["Error"] = "You have already submitted your MIS. Editing is not allowed.";

                return RedirectToAction("MyTasks");
            }

            bool result = false;

            //=========================
            // SAVE DRAFT
            //=========================
            if (action == "Draft")
            {
                result = repo.SaveEmployeeTasks(model, employeeId, "Draft");

                if (result)
                {
                    TempData["Success"] = "Draft saved successfully.";
                }
                else
                {
                    TempData["Error"] = "Unable to save draft.";
                }
            }

            //=========================
            // FINAL SUBMIT
            //=========================
            else if (action == "Submit")
            {
                if (!repo.IsSubmissionOpen(employeeId))
                {
                    TempData["Error"] =
                        "Final submission is allowed only during the MIS period.";

                    model = repo.GetEmployeeTasks(employeeId);

                    return View(model);
                }

                bool allCompleted = model.Tasks.All(t => t.IsCompleted);

                if (!allCompleted)
                {
                    TempData["Error"] = "Please complete all assigned tasks before final submission.";

                    model = repo.GetEmployeeTasks(employeeId);

                    return View(model);
                }

                // Validate completed tasks
                DateTime fromDate = model.FromDate;
                DateTime toDate = model.ToDate;

                foreach (var task in model.Tasks)
                {
                    if (task.IsCompleted)
                    {
                        if (task.DoneDate == null)
                        {
                            TempData["Error"] = "Done Date is mandatory for all completed tasks.";
                            model = repo.GetEmployeeTasks(employeeId);
                            return View(model);
                        }

                        if (task.DoneDate < fromDate || task.DoneDate > toDate)
                        {
                            TempData["Error"] = "Done Date must be between the MIS Reporting Period.";
                            model = repo.GetEmployeeTasks(employeeId);
                            return View(model);
                        }
                    }
                }

                result = repo.SaveEmployeeTasks(model, employeeId, "Submitted");

                if (result)
                {
                    TempData["Success"] = "Tasks submitted successfully.";

                    return RedirectToAction("MyTasks");
                }
            }

            model = repo.GetEmployeeTasks(employeeId);

            return View(model);
        }

        //========================================
        // SUBMITTED TASKS
        //========================================
        public ActionResult SubmittedTasks()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

    }
}