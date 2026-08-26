using ATTSystems.QMS.Data;
using ATTSystems.QMS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;

namespace ATTSystems.QMS.Controllers
{
    public class DisplayController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DisplayController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            var servingQueues = await _context.QueueTokens.Include(x => x.Counter).Where(x => x.DepartmentId == id && x.StatusId == 3).OrderBy(x => x.CounterId).ToListAsync();
            var waitingQueues = await _context.QueueTokens.Where(x => x.DepartmentId == id && x.StatusId == 1).OrderBy(x => x.PriorityOrder).ThenBy(x => x.Id).Take(5).ToListAsync();
            var skippedQueues = await _context.QueueTokens.Where(x => x.DepartmentId == id && x.StatusId == 5).OrderByDescending(x => x.Id).Take(5).ToListAsync();
            ViewBag.Department = department;
            ViewBag.ServingQueues = servingQueues;
            // Ensure legacy view property name is populated so the view
            // that references ViewBag.CurrentQueues continues to work.
            ViewBag.CurrentQueues = servingQueues;
            ViewBag.WaitingQueues = waitingQueues;
            ViewBag.SkippedQueues = skippedQueues;
            return View();
        }

        public async Task<IActionResult> MainDisplay()
        {
            return View();
        }
        public async Task<IActionResult> GetDisplayData()
        {
            try
            {
                var viewModel = new DisplayViewModel();
                viewModel.CurrentDateTime = DateTime.Now;

                viewModel.HospitalName = "City Hospital";
                // Get department video URL (you can store this in Department table or app settings)
                viewModel.DepartmentVideoUrl = "https://www.youtube.com/watch?v=NdjALV5a5yk";
                // Get all tokens for this department
                var queueTokens = await _context.QueueTokens.Include(x => x.Status).Include(d => d.Department).Include(x => x.Counter).Include(x=>x.Doctor).ToListAsync();
                if (queueTokens.Any())
                {
                    var departmentId = queueTokens.Select(x => x.DepartmentId).FirstOrDefault();

                    var counter = await _context.Counters.Where(x => x.DepartmentId == departmentId).FirstOrDefaultAsync();
                    var currentTokens = queueTokens.OrderBy(x => x.PriorityLevel).ThenBy(x => x.CalledTime).Take(10)
                        .Select(x => new DisplayViewModel.CurrentToken
                        {

                            TokenNumber = x.TokenNumber,
                            CounterName = x.Counter?.CounterName ?? "",
                            RoomNumber = x.Counter != null ? x.Counter.CounterNumber : null,
                            DepartmentName = x.Department != null ? x.Department.DepartmentName : null,
                            Status = x.Status.StatusName,
                            IsEmergency = x.PriorityLevel == 1,
                            IsVIP = x.PriorityLevel == 2,
                            PatientName = x.CustomerName ?? "Patient",
                            QueueDate = x.QueueDate,
                            Doctor=x.Doctor.FullName
                        })
                        .ToList();
                    viewModel.CurrentTokens = currentTokens;
                    var counters = await _context.Counters
                        .Select(c => new DisplayViewModel.CounterStatus
                        {
                            CounterName = c.CounterName,
                            Status = c.QueueTokens.Any(t => t.StatusId == 2 || t.StatusId == 3 || t.StatusId == 4) ? "Busy" : "Available",
                            CurrentToken = c.QueueTokens
                                .Where(t => t.StatusId == 2 || t.StatusId == 3 || t.StatusId == 4)
                                .OrderByDescending(t => t.CalledTime)
                                .Select(t => t.TokenNumber)
                                .FirstOrDefault()
                        })
                        .ToListAsync();

                    viewModel.CounterStatu = counters;
                }
                else
                {
                    // No tokens found - show empty state
                    viewModel.CurrentTokens = new List<DisplayViewModel.CurrentToken>();
                }

                return Ok(new { success = true, data = viewModel });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        public async Task<IActionResult> CounterDisplay()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> GetCurrentToken()
        {

            string macAddress = NetworkInterface
            .GetAllNetworkInterfaces()
            .Where(nic =>
                nic.OperationalStatus == OperationalStatus.Up &&
                nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .Select(nic => nic.GetPhysicalAddress().ToString())
            .FirstOrDefault();

            var terminal = await _context.Terminals.Where(x => x.MacAddress == macAddress).FirstOrDefaultAsync();
            var counter = await _context.Counters.Where(x => x.Id == terminal.CounterId).FirstOrDefaultAsync();


            // Current token being served
            var currentToken = await _context.QueueTokens
                .Where(x => x.CounterId == terminal.CounterId && x.StatusId == 2)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            // Next waiting token
            var nextToken = await _context.QueueTokens
                .Where(x => x.StatusId == 1 && x.CounterId == terminal.CounterId)
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            return Json(new
            {
                hospital = "City Hospital",
                token = currentToken?.TokenNumber ?? "--",
                counter = counter.CounterName,
                nextToken = nextToken?.TokenNumber ?? "--",
                message = "PLEASE PROCEED"
            });
        }
    }
}
