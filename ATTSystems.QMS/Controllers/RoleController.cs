using ATTSystems.QMS.Data;
using ATTSystems.QMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Controllers
{
    [Authorize(Roles = "Admin")]

    public class RoleController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoleController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST

        public async Task<IActionResult> Index()
        {
            var roles =
                await _context.Roles
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

            return View(roles);
        }

        // GET ROLE

        [HttpGet]

        public async Task<JsonResult> GetById(int id)
        {
            var role =
                await _context.Roles
                    .FindAsync(id);

            return Json(role);
        }

        // SAVE

        [HttpPost]

        public async Task<IActionResult> Save(
            Role model)
        {
            model.IsActive =
                Request.Form["IsActive"] == "on";

            if (model.Id == 0)
            {
                model.CreatedDate =
                    DateTime.Now;

                _context.Roles.Add(model);
            }
            else
            {
                var existingRole =
                    await _context.Roles
                        .FindAsync(model.Id);

                if (existingRole != null)
                {
                    existingRole.RoleName =
                        model.RoleName;

                    existingRole.Description =
                        model.Description;

                    existingRole.IsActive =
                        model.IsActive;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Role saved successfully";

            return RedirectToAction("Index");
        }

        // DELETE

        public async Task<IActionResult> Delete(int id)
        {
            var role =
                await _context.Roles
                    .FindAsync(id);

            if (role != null)
            {
                _context.Roles.Remove(role);

                await _context.SaveChangesAsync();
            }

            TempData["Success"] =
                "Role deleted successfully";

            return RedirectToAction("Index");
        }
    }
}

