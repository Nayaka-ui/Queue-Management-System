using ATTSystems.QMS.Data;
using ATTSystems.QMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Controllers
{
    [Authorize(Roles = "Admin")]

    public class PriorityController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PriorityController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST

        public async Task<IActionResult> Index()
        {
            var priorities =
                await _context.Priorities
                    .OrderBy(x => x.PriorityOrder)
                    .ToListAsync();

            return View(priorities);
        }

        // GET BY ID

        [HttpGet]

        public async Task<JsonResult> GetById(int id)
        {
            var priority =
                await _context.Priorities
                    .FindAsync(id);

            return Json(priority);
        }

        // SAVE

        [HttpPost]

        public async Task<IActionResult> Save(
            Priority model)
        {
            model.IsActive =
                Request.Form["IsActive"] == "on";

            if (model.Id == 0)
            {
                model.CreatedDate =
                    DateTime.Now;

                _context.Priorities
                    .Add(model);
            }
            else
            {
                var existingPriority =
                    await _context.Priorities
                        .FindAsync(model.Id);

                if (existingPriority != null)
                {
                    existingPriority.PriorityName =
                        model.PriorityName;

                    existingPriority.PriorityOrder =
                        model.PriorityOrder;

                    existingPriority.ColorCode =
                        model.ColorCode;

                    existingPriority.IsActive =
                        model.IsActive;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Priority saved successfully";

            return RedirectToAction("Index");
        }

        // DELETE

        public async Task<IActionResult> Delete(int id)
        {
            var priority =
                await _context.Priorities
                    .FindAsync(id);

            if (priority != null)
            {
                _context.Priorities
                    .Remove(priority);

                await _context.SaveChangesAsync();
            }

            TempData["Success"] =
                "Priority deleted successfully";

            return RedirectToAction("Index");
        }
    }
}

