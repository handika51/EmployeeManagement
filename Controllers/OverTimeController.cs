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
    public class OverTimeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OverTimeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var totalRecords = await _context.OverTimes.CountAsync();

            var overtimes = await _context.OverTimes
                .Include(o => o.Employee)
                .OrderBy(o => o.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            return View(overtimes);
        }

        public IActionResult Create()
        {
            ViewBag.Employees = new SelectList(_context.Employees, "Id", "NIK");
            return PartialView("_Form", new OverTime { TimeStart = DateTime.Now, TimeFinish = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EmployeeId,TimeStart,TimeFinish,ActualHours,CalculatedHours")] OverTime overtime)
        {
            if (ModelState.IsValid)
            {
                if (overtime.TimeFinish <= overtime.TimeStart)
                {
                    return Json(new { success = false, message = "Time Finish must be greater than Time Start." });
                }

                var span = overtime.TimeFinish - overtime.TimeStart;
                overtime.ActualHours = (int)Math.Floor(span.TotalHours);

                if (overtime.ActualHours == 0)
                {
                    return Json(new { success = false, message = "Actual Hours cannot be 0. Time difference must be at least 1 hour after rounding down." });
                }

                if (overtime.ActualHours > 3)
                {
                     return Json(new { success = false, message = "Actual Hours cannot exceed 3 hours." });
                }
                
                overtime.CalculatedHours = overtime.ActualHours * 2;

                _context.Add(overtime);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Overtime record created successfully.";
                return Json(new { success = true });
            }
            ViewBag.Employees = new SelectList(_context.Employees, "Id", "NIK", overtime.EmployeeId);
            return PartialView("_Form", overtime);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var overtime = await _context.OverTimes.FindAsync(id);
            if (overtime == null)
            {
                return NotFound();
            }
            ViewBag.Employees = new SelectList(_context.Employees, "Id", "NIK", overtime.EmployeeId);
            return PartialView("_Form", overtime);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EmployeeId,TimeStart,TimeFinish,ActualHours,CalculatedHours")] OverTime overtime)
        {
            if (id != overtime.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (overtime.TimeFinish <= overtime.TimeStart)
                {
                    return Json(new { success = false, message = "Time Finish must be greater than Time Start." });
                }

                var span = overtime.TimeFinish - overtime.TimeStart;
                overtime.ActualHours = (int)Math.Floor(span.TotalHours);

                if (overtime.ActualHours == 0)
                {
                    return Json(new { success = false, message = "Actual Hours cannot be 0. Time difference must be at least 1 hour after rounding down." });
                }

                if (overtime.ActualHours > 3)
                {
                    return Json(new { success = false, message = "Actual Hours cannot exceed 3 hours." });
                }

                overtime.CalculatedHours = overtime.ActualHours * 2;

                try
                {
                    _context.Update(overtime);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Overtime record updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OverTimeExists(overtime.Id))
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
            ViewBag.Employees = new SelectList(_context.Employees, "Id", "NIK", overtime.EmployeeId);
            return PartialView("_Form", overtime);
        }
        
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var overtime = await _context.OverTimes.FindAsync(id);
             if (overtime == null)
            {
                 return Json(new { success = false, message = "Record not found." });
            }
            
            _context.OverTimes.Remove(overtime);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Overtime record deleted successfully.";
            return Json(new { success = true });
        }

        private bool OverTimeExists(int id)
        {
            return _context.OverTimes.Any(e => e.Id == id);
        }
    }
}
