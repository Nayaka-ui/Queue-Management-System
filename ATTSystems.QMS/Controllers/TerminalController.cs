using ATTSystems.QMS.Data;
using ATTSystems.QMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Controllers
{
    [Authorize(Roles = "Admin")]

    public class TerminalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TerminalController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // INDEX

        public async Task<IActionResult> Index()
        {
            var terminals =
                await _context.Terminals
                    .Include(x => x.Department)
                    .Include(x => x.Counter)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

            ViewBag.Departments =
                await _context.Departments
                    .Where(x => x.IsActive)
                    .ToListAsync();

            ViewBag.Counters =
                await _context.Counters
                    .Where(x => x.IsActive)
                    .ToListAsync();

            return View(terminals);
        }

        // GET BY ID

        public async Task<IActionResult>
            GetById(int id)
        {
            var terminal =
                await _context.Terminals
                    .FirstOrDefaultAsync(x =>
                        x.Id == id);

            return Json(terminal);
        }

        // SAVE

        [HttpPost]

        public async Task<IActionResult>
            Save(Terminal model)
        {
            if (model.Id == 0)
            {
                model.CreatedDate =
                    DateTime.Now;

                _context.Terminals
                    .Add(model);
            }
            else
            {
                var existing =
                    await _context.Terminals
                        .FindAsync(model.Id);

                existing.TerminalName =
                    model.TerminalName;

                existing.MacAddress =
                    model.MacAddress;

                existing.IpAddress =
                    model.IpAddress;

                existing.DepartmentId =
                    model.DepartmentId;

                existing.CounterId =
                    model.CounterId;

                existing.DeviceType =
                    model.DeviceType;

                existing.IsActive =
                    model.IsActive;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Terminal saved successfully";

            return RedirectToAction("Index");
        }

        // DELETE

        public async Task<IActionResult>
            Delete(int id)
        {
            var terminal =
                await _context.Terminals
                    .FindAsync(id);

            if (terminal != null)
            {
                _context.Terminals
                    .Remove(terminal);

                await _context
                    .SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
