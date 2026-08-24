using System.Linq;
using System.Web.Mvc;
using MIS.Models;
using MIS.Repository;

namespace MIS.Controllers
{
    public class TaskController : Controller
    {
        MISRepository repo = new MISRepository();

        //========================================
        // TASK LIST
        //========================================
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            var model = repo.GetAssignedTasks();

            return View(model);
        }

        //========================================
        // GET : ASSIGN TASK
        //========================================
        public ActionResult Create()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            ViewBag.MISList = repo.GetOpenMIS();
            ViewBag.EmployeeList = repo.GetEmployees();

            return View();
        }

        //========================================
        // POST : ASSIGN MULTIPLE TASKS
        //========================================
        [HttpPost]
        public ActionResult Create(TaskAssignmentViewModel model)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            // Employee must be selected
            if (model.EmployeeID == null || model.EmployeeID <= 0)
            {
                ViewBag.Message = "Please select an employee.";
                ViewBag.EmployeeList = repo.GetEmployees();
                ViewBag.MISList = repo.GetOpenMIS();
                return View(model);
            }

            // Ensure TaskTitles list exists
            if (model.TaskTitles == null)
                model.TaskTitles = new System.Collections.Generic.List<string>();

            // Remove blank tasks
            model.TaskTitles.RemoveAll(t => string.IsNullOrWhiteSpace(t));

            if (model.TaskTitles.Count == 0)
            {
                ViewBag.Message = "Please enter at least one task name.";
                ViewBag.EmployeeList = repo.GetEmployees();
                ViewBag.MISList = repo.GetOpenMIS();
                return View(model);
            }

            // Get current open MIS Period
            model.MISWorkID = repo.GetOpenMISID();

            if (model.MISWorkID <= 0)
            {
                ViewBag.Message = "No open MIS period found. Please create an MIS period first.";
                ViewBag.EmployeeList = repo.GetEmployees();
                ViewBag.MISList = repo.GetOpenMIS();
                return View(model);
            }

            int createdBy = (int)Session["UserID"];

            string message;

            bool result = repo.AssignMultipleTasks(model, createdBy, out message);

            if (result)
            {
                TempData["Success"] = "Tasks Assigned Successfully.";
                return RedirectToAction("Index");
            }

            ViewBag.Message = message;

            ViewBag.EmployeeList = repo.GetEmployees();
            ViewBag.MISList = repo.GetOpenMIS();

            return View(model);
        }

        //========================================
        // GET : EDIT TASK
        //========================================
        public ActionResult EditTask(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            var model = repo.GetEditTaskByID(id);

            if (model == null)
            {
                TempData["Error"] = "Task not found.";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        //========================================
        // POST : EDIT TASK
        //========================================
        [HttpPost]
        public ActionResult EditTask(EditTaskModel model)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            string errorMessage;

            bool result = repo.UpdateTask(model, out errorMessage);

            if (result)
            {
                TempData["Success"] = "Task updated successfully.";
                return RedirectToAction("Index");
            }

            // Re-populate read-only display fields before returning the view
            var refreshed = repo.GetEditTaskByID(model.TaskID);
            if (refreshed != null)
            {
                model.EmployeeName = refreshed.EmployeeName;
                model.MISPeriod    = refreshed.MISPeriod;
                model.HasStarted   = refreshed.HasStarted;
            }

            ViewBag.Message = errorMessage;

            return View(model);
        }
    }
}