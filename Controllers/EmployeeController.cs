using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmployeeManagement.Data;
using EmployeeManagement.Models;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            // Use Raw SQL Query as per constraint
            var totalRecords = await _context.Employees.CountAsync();
            
            var employees = await _context.Employees
                .FromSqlRaw("SELECT * FROM Employees ORDER BY Id OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY", (page - 1) * pageSize, pageSize)
                .Include(e => e.Department)
                .ToListAsync();

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            return View(employees);
        }


        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
            return PartialView("_Form", new Employee());
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NIK,Name,DepartmentId,Position,Allowances")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                if (await _context.Employees.AnyAsync(e => e.NIK == employee.NIK))
                {
                    return Json(new { success = false, message = "NIK already exists." });
                }

                _context.Add(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee created successfully.";
                return Json(new { success = true });
            }
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", employee.DepartmentId);
            return PartialView("_Form", employee);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", employee.DepartmentId);
            return PartialView("_Form", employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NIK,Name,DepartmentId,Position,Allowances")] Employee employee)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (await _context.Employees.AnyAsync(e => e.NIK == employee.NIK && e.Id != employee.Id))
                {
                    return Json(new { success = false, message = "NIK already exists." });
                }

                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Employee updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return Json(new { success = true });
            }
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", employee.DepartmentId);
            return PartialView("_Form", employee);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                 return Json(new { success = false, message = "Employee not found." });
            }

            if (await _context.OverTimes.AnyAsync(o => o.EmployeeId == id))
            {
                 return Json(new { success = false, message = "Cannot delete employee with existing overtime records." });
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Employee deleted successfully.";
            return Json(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> CheckNikUniqueness(string nik, int id = 0)
        {
            bool isUnique = !await _context.Employees.AnyAsync(e => e.NIK == nik && e.Id != id);
            return Json(new { isUnique = isUnique });
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }
    }
}
