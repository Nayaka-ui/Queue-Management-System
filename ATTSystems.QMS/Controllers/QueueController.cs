using ATTSystems.QMS.Data;
using ATTSystems.QMS.Hubs;
using ATTSystems.QMS.Models;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Controllers
{
    [Authorize(Roles = "Admin,Reception,CounterStaff")]

    public class QueueController : Controller
    {
        private readonly ApplicationDbContext  _context;

        private readonly IHubContext<QueueHub>
            _hubContext;

        public QueueController(
            ApplicationDbContext context,
            IHubContext<QueueHub> hubContext)
        {
            _context = context;

            _hubContext = hubContext;
        }

        // COUNTER SCREEN

        [Authorize(Roles =
            "Admin,CounterStaff")]

        public async Task<IActionResult> Counter()
        {
            var username =
                User.Identity.Name;

            var currentUser =
                await _context.Users

                    .Include(x => x.Department)

                    .Include(x => x.Role)

                    .FirstOrDefaultAsync(x =>
                        x.Username == username);

            if (currentUser == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            bool isAdmin =
                currentUser.Role.RoleName
                    == "Admin";

            // CURRENT TOKEN

            var currentTokenQuery =
                _context.QueueTokens

                    .Include(x => x.Department)

                    .Include(x => x.Patient)

                    .Where(x =>
                        x.StatusId == 2);

            if (!isAdmin)
            {
                currentTokenQuery =
                    currentTokenQuery.Where(x =>
                        x.DepartmentId ==
                        currentUser.DepartmentId);
            }

            var currentToken =
                await currentTokenQuery

                    .OrderByDescending(x =>
                        x.Id)

                    .FirstOrDefaultAsync();

            // WAITING

            var waitingQuery =
                _context.QueueTokens

                    .Include(x => x.Department)

                    .Include(x => x.Patient)

                    .Where(x =>
                        x.StatusId == 1);

            if (!isAdmin)
            {
                waitingQuery =
                    waitingQuery.Where(x =>
                        x.DepartmentId ==
                        currentUser.DepartmentId);
            }

            var waitingQueues =
                await waitingQuery

                    .OrderBy(x =>
                        x.PriorityOrder)

                    .ThenBy(x =>
                        x.Id)

                    .ToListAsync();

            // COMPLETED

            var completedQuery =
                _context.QueueTokens

                    .Include(x => x.Department)

                    .Include(x => x.Patient)

                    .Where(x =>
                        x.StatusId == 4);

            if (!isAdmin)
            {
                completedQuery =
                    completedQuery.Where(x =>
                        x.DepartmentId ==
                        currentUser.DepartmentId);
            }

            var completedQueues =
                await completedQuery

                    .OrderByDescending(x =>
                        x.Id)

                    .Take(20)

                    .ToListAsync();

            // SKIPPED

            var skippedQuery =
                _context.QueueTokens

                    .Include(x => x.Department)

                    .Include(x => x.Patient)

                    .Where(x =>
                        x.StatusId == 5);

            if (!isAdmin)
            {
                skippedQuery =
                    skippedQuery.Where(x =>
                        x.DepartmentId ==
                        currentUser.DepartmentId);
            }

            var skippedQueues =
                await skippedQuery

                    .OrderByDescending(x =>
                        x.Id)

                    .Take(20)

                    .ToListAsync();

            // VIEWBAG

            ViewBag.CurrentToken =
                currentToken;

            ViewBag.WaitingQueues =
                waitingQueues;

            ViewBag.CompletedQueues =
                completedQueues;

            ViewBag.SkippedQueues =
                skippedQueues;

            ViewBag.CalledCount =
                currentToken != null ? 1 : 0;

            ViewBag.WaitingCount =
                waitingQueues.Count;

            ViewBag.CompletedCount =
                completedQueues.Count;

            ViewBag.SkippedCount =
                skippedQueues.Count;

            ViewBag.Departments =
                await _context.Departments

                    .Where(x =>
                        x.IsActive == true)

                    .ToListAsync();

            return View();
        }

        // CALL NEXT

        [HttpPost]

        [Authorize(Roles =
            "Admin,CounterStaff")]

        public async Task<IActionResult> CallNext()
        {
            var username =
                User.Identity.Name;

            var currentUser =
                await _context.Users

                    .Include(x => x.Department)

                    .FirstOrDefaultAsync(x =>
                        x.Username == username);

            if (currentUser == null)
            {
                return RedirectToAction(
                    "Counter");
            }

            int? departmentId =
                currentUser.DepartmentId;

            // COMPLETE PREVIOUS TOKEN

            var previousToken =
                await _context.QueueTokens

                    .Where(x =>
                        x.StatusId == 2
                        &&
                        x.DepartmentId ==
                            departmentId)

                    .OrderByDescending(x =>
                        x.Id)

                    .FirstOrDefaultAsync();

            if (previousToken != null)
            {
                previousToken.StatusId = 4;

                previousToken.CompletedTime =
                    DateTime.Now;
            }

            // NEXT TOKEN

            var nextToken =
                await _context.QueueTokens

                    .Where(x =>
                        x.StatusId == 1
                        &&
                        x.DepartmentId ==
                            departmentId)

                    .OrderBy(x =>
                        x.PriorityOrder)

                    .ThenBy(x =>
                        x.Id)

                    .FirstOrDefaultAsync();

            if (nextToken != null)
            {
                nextToken.StatusId = 2;

                nextToken.CalledTime =
                    DateTime.Now;

                nextToken.ServiceStartTime =
                    DateTime.Now;
            }

            await _context.SaveChangesAsync();

            // REALTIME

            await _hubContext.Clients.All
                .SendAsync("QueueUpdated");

            return RedirectToAction(
                "Counter");
        }

        // COMPLETE

        [HttpPost]

        public async Task<IActionResult> Complete()
        {
            var token =
                await _context.QueueTokens

                    .Where(x =>
                        x.StatusId == 2)

                    .OrderByDescending(x =>
                        x.Id)

                    .FirstOrDefaultAsync();

            if (token != null)
            {
                token.StatusId = 4;

                token.CompletedTime =
                    DateTime.Now;

                await _context.SaveChangesAsync();

                await _hubContext.Clients.All
                    .SendAsync("QueueUpdated");
            }

            return RedirectToAction(
                "Counter");
        }

        // SKIP

        [HttpPost]

        public async Task<IActionResult> Skip()
        {
            var token =
                await _context.QueueTokens

                    .Where(x =>
                        x.StatusId == 2)

                    .OrderByDescending(x =>
                        x.Id)

                    .FirstOrDefaultAsync();

            if (token != null)
            {
                token.StatusId = 5;

                token.MissedDateTime =
                    DateTime.Now;

                await _context.SaveChangesAsync();

                await _hubContext.Clients.All
                    .SendAsync("QueueUpdated");
            }

            return RedirectToAction(
                "Counter");
        }

        // TRANSFER QUEUE

        [HttpPost]

        public async Task<IActionResult> TransferQueue(int tokenId, int transferDepartmentId)
        {
            var token =
                await _context.QueueTokens

                    .FirstOrDefaultAsync(x =>
                        x.Id == tokenId);

            if (token == null)
            {
                return RedirectToAction(
                    "Counter");
            }

            token.DepartmentId =
                transferDepartmentId;

            token.StatusId = 1;

            token.CalledTime = null;

            token.ServiceStartTime = null;

            token.UpdatedDate =
                DateTime.Now;

            await _context.SaveChangesAsync();

            await _hubContext.Clients.All
                .SendAsync("QueueUpdated");

            return RedirectToAction(
                "Counter");
        }

        // =====================================
        // GENERATE TOKEN - GET
        // =====================================

        [Authorize(Roles =
            "Admin,Reception")]

        [HttpGet]

        public async Task<IActionResult>
            Generate()
        {
            // LOAD DEPARTMENTS

            ViewBag.Departments =
                await _context.Departments

                    .Where(x =>
                        x.IsActive == true)

                    .OrderBy(x =>
                        x.DepartmentName)

                    .ToListAsync();

            // LOAD SERVICES

            ViewBag.Services =
                await _context.Services

                    .Where(x =>
                        x.IsActive == true)

                    .OrderBy(x =>
                        x.ServiceName)

                    .ToListAsync();

            return View();
        }

        // =====================================
        // GENERATE TOKEN - POST
        // =====================================

        [Authorize(Roles =
            "Admin,Reception")]

        [HttpPost]

        public async Task<IActionResult>
            Generate(
                int departmentId,
                int? serviceId,
                string priorityType,
                string patientName,
                string mobileNumber,
                string gender,
                int? age)
        {
            // GET DEPARTMENT

            var department =
                await _context.Departments

                    .FirstOrDefaultAsync(x =>
                        x.Id == departmentId);

            if (department == null)
            {
                TempData["Error"] =
                    "Department not found";

                return RedirectToAction(
                    "Generate");
            }

            // PRIORITY ORDER

            int priorityOrder = 2;

            if (priorityType == "Emergency")
            {
                priorityOrder = 0;
            }
            else if (priorityType == "VIP")
            {
                priorityOrder = 1;
            }

            // CREATE PATIENT

            var patient =
                new Patient
                {
                    PatientName =
                        patientName,

                    MobileNumber =
                        mobileNumber,

                    Gender =
                        gender,

                    Age =
                        age,

                    CreatedDate =
                        DateTime.Now
                };

            _context.Patients.Add(patient);

            await _context.SaveChangesAsync();

            // TOKEN COUNT

            var today =
                DateOnly.FromDateTime(
                    DateTime.Today);

            var tokenCount =
                await _context.QueueTokens

                    .CountAsync(x =>
                        x.DepartmentId ==
                            departmentId
                        &&
                        x.QueueDate ==
                            today);

            // TOKEN NUMBER

            string tokenNumber =
                $"{department.Prefix}" +
                $"{(tokenCount + 1)
                    .ToString("D3")}";

            // CREATE QUEUE TOKEN

            var queue =
                new QueueToken
                {
                    TokenNumber =
                        tokenNumber,

                    PatientId =
                        patient.Id,

                    DepartmentId =
                        departmentId,

                    ServiceId =
                        serviceId,

                    PriorityType =
                        priorityType,

                    PriorityOrder =
                        priorityOrder,

                    StatusId = 1,

                    QueueDate =
                        today,

                    IssuedTime =
                        DateTime.Now,

                    CreatedDate =
                        DateTime.Now
                };

            _context.QueueTokens.Add(queue);

            await _context.SaveChangesAsync();

            // SIGNALR REALTIME

            await _hubContext.Clients.All
                .SendAsync("QueueUpdated");

            // SUCCESS MESSAGE

            TempData["Success"] =
                $"Token Generated : {tokenNumber}";

            // RETURN TOKEN DETAILS

            ViewBag.GeneratedToken =
                tokenNumber;

            ViewBag.GeneratedPriority =
                priorityType;

            ViewBag.PatientName =
                patientName;

            // RELOAD DROPDOWNS

            ViewBag.Departments =
                await _context.Departments

                    .Where(x =>
                        x.IsActive == true)

                    .OrderBy(x =>
                        x.DepartmentName)

                    .ToListAsync();

            ViewBag.Services =
                await _context.Services

                    .Where(x =>
                        x.IsActive == true)

                    .OrderBy(x =>
                        x.ServiceName)

                    .ToListAsync();

            return View();
        }

// =====================================
// QUEUE LIST
// =====================================

[Authorize(Roles =
    "Admin,Reception,CounterStaff")]

public async Task<IActionResult>
    List(
        string? search,
        int? departmentId,
        int? statusId)
        {
            var today =
                DateOnly.FromDateTime(
                    DateTime.Today);

            // BASE QUERY

            var query =
                _context.QueueTokens

                    .Include(x => x.Patient)

                    .Include(x => x.Department)

                    .Include(x => x.Service)

                    .Include(x => x.Status)

                    .AsQueryable();

            // TODAY FILTER

            query =
                query.Where(x =>
                    x.QueueDate == today);

            // SEARCH

            if (!string.IsNullOrEmpty(search))
            {
                query =
                    query.Where(x =>

                        x.TokenNumber
                            .Contains(search)

                        ||

                        x.Patient.PatientName
                            .Contains(search)

                        ||

                        x.Patient.MobileNumber
                            .Contains(search));
            }

            // DEPARTMENT FILTER

            if (departmentId.HasValue)
            {
                query =
                    query.Where(x =>
                        x.DepartmentId ==
                            departmentId);
            }

            // STATUS FILTER

            if (statusId.HasValue)
            {
                query =
                    query.Where(x =>
                        x.StatusId ==
                            statusId);
            }

            // LOAD DATA

            var queues =
                await query

                    .OrderByDescending(x =>
                        x.Id)

                    .ToListAsync();

            // DROPDOWNS

            ViewBag.Departments =
                await _context.Departments

                    .Where(x =>
                        x.IsActive == true)

                    .OrderBy(x =>
                        x.DepartmentName)

                    .ToListAsync();

            ViewBag.Statuses =
                await _context.QueueStatuses

                    .OrderBy(x =>
                        x.Id)

                    .ToListAsync();

            // COUNTS

            ViewBag.TotalCount =
                queues.Count;

            ViewBag.WaitingCount =
                queues.Count(x =>
                    x.StatusId == 1);

            ViewBag.CalledCount =
                queues.Count(x =>
                    x.StatusId == 2);

            ViewBag.CompletedCount =
                queues.Count(x =>
                    x.StatusId == 4);

            ViewBag.SkippedCount =
                queues.Count(x =>
                    x.StatusId == 5);

            // FILTER VALUES

            ViewBag.Search =
                search;

            ViewBag.DepartmentId =
                departmentId;

            ViewBag.StatusId =
                statusId;

            return View(queues);
        }

    }
}
