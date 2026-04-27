using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;   
using Practical14.Models;

namespace Practical14.Controllers
{
    // Making a fat controller to make it simpler. Though I would have used a service layer in real world application
    // to separate business logic from controller and make it more maintainable and testable. The controller is scaffolded
    // using Entity Framework and then modified to add pagination and search functionality.
    public class EmployeesController : Controller
    {
        // As no in built dependency injection is set up, I will directly instantiate the DbContext here making a tightly coupled code.
        private readonly Practical14DbEntities db = new Practical14DbEntities();
        private const int PageSize = 10;

        public ActionResult Index(string searchTerm = "", int page = 1)
        {
            var query = db.Employees.Where(e => e.Name.Contains(searchTerm));

            var totalRecords = query.Count();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Max(1, Math.Min(page, totalPages));

            var employees = query
                .OrderBy(e => e.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            var model = new EmployeeListViewModel
            {
                Employees = employees,
                SearchTerm = searchTerm,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalRecords = totalRecords
            };
            return View(model);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Name,DOB,Age")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                db.Employees.Add(employee);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(employee);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var employee = db.Employees.Find(id);
            if (employee == null)
            {
                return HttpNotFound();
            }

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,DOB,Age")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                db.Entry(employee).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(employee);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var employee = db.Employees.Find(id);
            if (employee == null)
            {
                return HttpNotFound();
            }

            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var employee = db.Employees.Find(id);
            if (employee != null)
            {
                db.Employees.Remove(employee);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

    }
}