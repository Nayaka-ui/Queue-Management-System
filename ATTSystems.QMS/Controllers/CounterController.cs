using ATTSystems.QMS.Data;
using ATTSystems.QMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Controllers
{
    [Authorize(Roles = "Admin")]

    public class CounterController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CounterController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST

        public async Task<IActionResult> Index()
        {
            var counters =
                await _context.Counters
                    .Include(x => x.Department)
                    .OrderBy(x => x.CounterNumber).Where(x => x.IsActive == true)
                    .ToListAsync();

            ViewBag.Departments =
                await _context.Departments
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.DepartmentName)
                    .ToListAsync();

            return View(counters);
        }

        // GET BY ID

        [HttpGet]

        public async Task<JsonResult> GetById(int id)
        {
            var counter =
                await _context.Counters
                    .FindAsync(id);

            return Json(counter);
        }

        // SAVE

        [HttpPost]

        public async Task<IActionResult> Save(
            Counter model)
        {
            model.IsActive =
                Request.Form["IsActive"] == "on";

            if (model.Id == 0)
            {
                _context.Counters
                    .Add(model);
            }
            else
            {
                var existingCounter =
                    await _context.Counters
                        .FindAsync(model.Id);

                if (existingCounter != null)
                {
                    existingCounter.CounterName =
                        model.CounterName;

                    existingCounter.CounterNumber =
                        model.CounterNumber;

                    existingCounter.DepartmentId =
                        model.DepartmentId;

                    existingCounter.CompanyId =
                        model.CompanyId;

                    existingCounter.IsActive =
                        model.IsActive;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Counter saved successfully";

            return RedirectToAction("Index");
        }

        // DELETE

        public async Task<IActionResult> Delete(int id)
        {
            var counter = await _context.Counters.FindAsync(id);

            if (counter != null)
            {
                counter.IsActive = false;
                _context.Counters.Update(counter);

                await _context.SaveChangesAsync();
            }

            TempData["Success"] =
                "Counter deleted successfully";

            return RedirectToAction("Index");
        }


    }
}

