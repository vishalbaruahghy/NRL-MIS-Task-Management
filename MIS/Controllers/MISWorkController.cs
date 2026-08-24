using System.Web.Mvc;
using MIS.Models;
using MIS.Repository;

namespace MIS.Controllers
{
    public class MISWorkController : Controller
    {
        MISRepository repo = new MISRepository();

        // ==========================================
        // MIS Reporting Period List
        // ==========================================
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            var model = repo.GetMISPeriods();

            return View(model);
        }

        // ==========================================
        // GET : Create MIS Reporting Period
        // ==========================================
        public ActionResult Create()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // ==========================================
        // POST : Create MIS Reporting Period
        // ==========================================
        [HttpPost]
        public ActionResult Create(MISWorkMaster model)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            if (ModelState.IsValid)
            {
                model.CreatedBy = (int)Session["UserID"];

                bool result = repo.AddMISPeriod(model);

                if (result)
                {
                    TempData["Success"] = "MIS Reporting Period Created Successfully.";

                    return RedirectToAction("Index");
                }

                ViewBag.Message = "Unable to create MIS Reporting Period.";
            }

            return View(model);
        }

        // ==========================================
        // GET : Edit MIS Reporting Period
        // ==========================================
        public ActionResult Edit(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            MISWorkMaster model = repo.GetMISPeriodByID(id);

            if (model == null)
                return HttpNotFound();

            return View(model);
        }

        // ==========================================
        // POST : Edit MIS Reporting Period
        // ==========================================
        [HttpPost]
        public ActionResult Edit(MISWorkMaster model)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            if (ModelState.IsValid)
            {
                bool result = repo.UpdateMISPeriod(model);

                if (result)
                {
                    TempData["Success"] = "MIS Reporting Period Updated Successfully.";

                    return RedirectToAction("Index");
                }

                ViewBag.Message = "Unable to update MIS Reporting Period.";
            }

            return View(model);
        }
        // ==========================================
        // DELETE MIS REPORTING PERIOD
        // ==========================================
        public ActionResult Delete(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            bool result = repo.DeleteMISPeriod(id);

            if (result)
            {
                TempData["Success"] = "MIS Reporting Period Deleted Successfully.";
            }
            else
            {
                TempData["Error"] = "Unable to delete MIS Reporting Period.";
            }

            return RedirectToAction("Index");
        }
        // ==========================================
        // OPEN MIS REPORTING PERIOD
        // ==========================================
        public ActionResult Open(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Login");

            bool result = repo.OpenMISPeriod(id);

            if (result)
            {
                TempData["Success"] = "MIS Reporting Period Opened Successfully.";
            }
            else
            {
                TempData["Error"] = "Unable to Open MIS Reporting Period.";
            }

            return RedirectToAction("Index");
        }
    }
}