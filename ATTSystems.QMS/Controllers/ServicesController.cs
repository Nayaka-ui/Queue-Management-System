using ATTSystems.QMS.Data;
using ATTSystems.QMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Controllers
{
    [Authorize(Roles = "Admin")]

    public class ServiceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServiceController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST

        public async Task<IActionResult> Index()
        {
            var services =
                await _context.Services
                    .Include(x => x.Department)
                    .OrderBy(x => x.DisplayOrder)
                    .ToListAsync();

            ViewBag.Departments =
                await _context.Departments
                    .Where(x => x.IsActive == true)
                    .OrderBy(x => x.DepartmentName)
                    .ToListAsync();

            return View(services);
        }

        // GET BY ID

        [HttpGet]

        public async Task<JsonResult> GetById(int id)
        {
            var service =
                await _context.Services
                    .FindAsync(id);

            return Json(service);
        }

        // SAVE

        [HttpPost]

        public async Task<IActionResult> Save(
            Service model)
        {
            model.IsActive =
                Request.Form["IsActive"] == "on";

            if (model.Id == 0)
            {
                model.CreatedDate =
                    DateTime.Now;

                _context.Services
                    .Add(model);
            }
            else
            {
                var existingService =
                    await _context.Services
                        .FindAsync(model.Id);

                if (existingService != null)
                {
                    existingService.ServiceName =
                        model.ServiceName;

                    existingService.ServiceCode =
                        model.ServiceCode;

                    existingService.DepartmentId =
                        model.DepartmentId;

                    existingService.DisplayOrder =
                        model.DisplayOrder;

                    existingService.AverageServiceTime =
                        model.AverageServiceTime;

                    existingService.IsActive =
                        model.IsActive;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Service saved successfully";

            return RedirectToAction("Index");
        }

        // DELETE

        public async Task<IActionResult> Delete(int id)
        {
            var service =
                await _context.Services
                    .FindAsync(id);

            if (service != null)
            {
                _context.Services
                    .Remove(service);

                await _context.SaveChangesAsync();
            }

            TempData["Success"] =
                "Service deleted successfully";

            return RedirectToAction("Index");
        }
    }
}

