using ATTSystems.QMS.Data;
using ATTSystems.QMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ATTSystems.QMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            ViewBag.TotalTokens =
                await _context.QueueTokens
                    .CountAsync(x => x.QueueDate == today);

            ViewBag.Waiting =
                await _context.QueueTokens
                    .CountAsync(x =>
                        x.QueueDate == today &&
                        x.StatusId == 1);

            ViewBag.Called =
                await _context.QueueTokens
                    .CountAsync(x =>
                        x.QueueDate == today &&
                        x.StatusId == 2);

            ViewBag.Completed =
                await _context.QueueTokens
                    .CountAsync(x =>
                        x.QueueDate == today &&
                        x.StatusId == 4);

            ViewBag.Missed =
                await _context.QueueTokens
                    .CountAsync(x =>
                        x.QueueDate == today &&
                        x.StatusId == 6);

            ViewBag.WaitingQueues =
                await _context.QueueTokens
                    .Include(x => x.Department)
                    .Where(x =>
                        x.QueueDate == today &&
                        x.StatusId == 1)
                    .OrderBy(x => x.Id)
                    .Take(10)
                    .ToListAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
