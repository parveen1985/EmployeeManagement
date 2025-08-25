using EmployeeApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace EmployeeApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 5; // records per page

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // Index with pagination
        public IActionResult Index(int? id, int page = 1)
        {
            var employee = id == null ? new Employee() : _context.Employees.Find(id);

            var employees = _context.Employees
                .OrderBy(e => e.Name)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            int totalRecords = _context.Employees.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / PageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Employees = employees;

            return View(employee);
        }

        [HttpPost]
        public IActionResult Save(Employee employee)
        {
            if (ModelState.IsValid)
            {
                if (employee.Id == 0)
                    _context.Employees.Add(employee);
                else
                    _context.Employees.Update(employee);

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            // Reload employees for failed validation
            ViewBag.Employees = _context.Employees.Take(PageSize).ToList();
            return View("Index", employee);
        }

        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
