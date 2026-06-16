using DevExpress.Web.Mvc;
using RehberMVC_Web.Models.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RehberMVC_Web.Controllers
{
    public class EmployeeGridViewController : Controller
    {
        // GET: EmployeeGridView
        public ActionResult Index()
        {
            return View();
        }

        RehberMVC_Web.Models.Db.RehberDatabaseEntities db = new RehberMVC_Web.Models.Db.RehberDatabaseEntities();

        [ValidateInput(false)]
        public ActionResult EmployeeGridViewPartial()
        {
            var model = db.Employees;
            return PartialView("~/Views/EmployeeGridView/_EmployeeGridViewPartial.cshtml", model.ToList());
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult EmployeeGridViewPartialAddNew([ModelBinder(typeof(DevExpressEditorsBinder))] RehberMVC_Web.Models.Db.Employee item)
        {
            var model = db.Employees;
            if (ModelState.IsValid)
            {
                try
                {
                    model.Add(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("~/Views/EmployeeGridView/_EmployeeGridViewPartial.cshtml", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult EmployeeGridViewPartialUpdate([ModelBinder(typeof(DevExpressEditorsBinder))] RehberMVC_Web.Models.Db.Employee item)
        {
            var model = db.Employees;
            if (ModelState.IsValid)
            {
                try
                {
                    var modelItem = model.FirstOrDefault(it => it.Id == item.Id);
                    if (modelItem != null)
                    {
                        this.TryUpdateModel(modelItem);
                        db.SaveChanges();
                    }
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            else
                ViewData["EditError"] = "Please, correct all errors.";
            return PartialView("~/Views/EmployeeGridView/_EmployeeGridViewPartial.cshtml", model.ToList());
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult EmployeeGridViewPartialDelete([ModelBinder(typeof(DevExpressEditorsBinder))] System.Int32 Id)
        {
            var model = db.Employees;
            if (Id >= 0)
            {
                try
                {
                    var item = model.FirstOrDefault(it => it.Id == Id);
                    if (item != null)
                        model.Remove(item);
                    db.SaveChanges();
                }
                catch (Exception e)
                {
                    ViewData["EditError"] = e.Message;
                }
            }
            return PartialView("~/Views/EmployeeGridView/_EmployeeGridViewPartial.cshtml", model.ToList());
        }
        public ActionResult DataItemTemplateAction(Employee model) {  

            return PartialView("DataItemTemplatePartial", model);  
        }
    }
}