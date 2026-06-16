using ATTSystems.QMS.Data;
using ATTSystems.QMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Controllers
{
    [Authorize(Roles = "Admin")]

    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Include(x => x.Role)
                .Include(x => x.Department)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            ViewBag.Roles =
                await _context.Roles
                    .Where(x => x.IsActive == true)
                    .ToListAsync();

            ViewBag.Departments =
                await _context.Departments
                    .Where(x => x.IsActive == true)
                    .ToListAsync();

            return View(users);
        }

        // GET USER

        [HttpGet]

        public async Task<JsonResult> GetById(int id)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == id);

            return Json(user);
        }

        // SAVE USER

        [HttpPost]

        public async Task<IActionResult> Save(
            User model)
        {
            if (model.Id == 0)
            {
                model.CreatedDate =
                    DateTime.Now;

                _context.Users.Add(model);
            }
            else
            {
                var existingUser =
                    await _context.Users
                        .FindAsync(model.Id);

                if (existingUser != null)
                {
                    existingUser.FullName =
                        model.FullName;

                    existingUser.Username =
                        model.Username;

                    existingUser.PasswordHash =
                        model.PasswordHash;

                    existingUser.RoleId =
                        model.RoleId;

                    existingUser.DepartmentId =
                        model.DepartmentId;

                    existingUser.CounterNumber =
                        model.CounterNumber;

                    existingUser.IsActive =
                        model.IsActive;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "User saved successfully";

            return RedirectToAction("Index");
        }

        // DELETE

        public async Task<IActionResult> Delete(int id)
        {
            var user =
                await _context.Users
                    .FindAsync(id);

            if (user != null)
            {
                _context.Users.Remove(user);

                await _context.SaveChangesAsync();
            }

            TempData["Success"] =
                "User deleted successfully";

            return RedirectToAction("Index");
        }
    }
}

