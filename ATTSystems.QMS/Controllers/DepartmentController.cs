using ATTSystems.QMS.Data;
using ATTSystems.QMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Controllers
{
    [Authorize(Roles = "Admin")]

    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST

        public async Task<IActionResult> Index()
        {
            var departments =
                await _context.Departments
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

            return View(departments);
        }

        // GET BY ID

        [HttpGet]

        public async Task<JsonResult> GetById(int id)
        {
            var department =  await _context.Departments.FindAsync(id);

            return Json(department);
        }

        // SAVE

        [HttpPost]

        public async Task<IActionResult> Save(Department model)
        {
            if (model.Id == 0)
            {
                model.CreatedDate = DateTime.Now;

                _context.Departments
                    .Add(model);
            }
           else
            {
                var existingDepartment =
                    await _context.Departments
                        .FindAsync(model.Id);

                if (existingDepartment != null)
                {
                    existingDepartment.DepartmentName =
                        model.DepartmentName;

                    existingDepartment.Prefix =
                        model.Prefix;

                    existingDepartment.Description =
                        model.Description;

                    existingDepartment.IsActive =
                        model.IsActive;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Department saved successfully";

            return RedirectToAction("Index");
        }

        // DELETE

        public async Task<IActionResult> Delete(int id)
        {
            var department =
                await _context.Departments
                    .FindAsync(id);

            if (department != null)
            {
                _context.Departments
                    .Remove(department);

                await _context.SaveChangesAsync();
            }

            TempData["Success"] =
                "Department deleted successfully";

            return RedirectToAction("Index");
        }
    }
}
