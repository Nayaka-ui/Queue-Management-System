using ATTSystems.QMS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Controllers
{
    public class DisplayController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DisplayController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            int id)
        {
            var department =
                await _context.Departments
                    .FindAsync(id);

            if (department == null)
            {
                return NotFound();
            }

            var servingQueues =
                await _context.QueueTokens
                    .Include(x => x.Counter)
                    .Where(x =>
                        x.DepartmentId == id
                        &&
                        x.StatusId == 2)
                    .OrderBy(x => x.CounterId)
                    .ToListAsync();

            var waitingQueues =
                await _context.QueueTokens
                    .Where(x =>
                        x.DepartmentId == id
                        &&
                        x.StatusId == 1)
                    .OrderBy(x => x.PriorityOrder)
                    .ThenBy(x => x.Id)
                    .Take(5)
                    .ToListAsync();

            var skippedQueues =
                await _context.QueueTokens
                    .Where(x =>
                        x.DepartmentId == id
                        &&
                        x.StatusId == 4)
                    .OrderByDescending(x => x.Id)
                    .Take(5)
                    .ToListAsync();

            ViewBag.Department =
                department;

            ViewBag.ServingQueues =
                servingQueues;

            ViewBag.WaitingQueues =
                waitingQueues;

            ViewBag.SkippedQueues =
                skippedQueues;

            return View();
        }
    }
}
