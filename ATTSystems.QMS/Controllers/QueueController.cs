using ATTSystems.QMS.Data;
using ATTSystems.QMS.Hubs;
using ATTSystems.QMS.Models;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using ATTSystems.QMS.Services;
namespace ATTSystems.QMS.Controllers
{
    [Authorize(Roles = "Admin,Reception,RadiologyCounterStaff,CounterStaff")]

    public class QueueController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly IHubContext<QueueHub> _hubContext;

        private readonly QueueService _queueService;


        public QueueController(ApplicationDbContext context, IHubContext<QueueHub> hubContext, QueueService queueService)
        {
            _context = context;
            _hubContext = hubContext;
            _queueService = queueService;
        }

        // COUNTER SCREEN

        [Authorize(Roles = "Admin,CounterStaff,RadiologyCounterStaff")]

        public async Task<IActionResult> RadiologyCounter(string searchText = "", int page = 1)
        {
            int pageSize = 10;

            var today = DateOnly.FromDateTime(DateTime.Today);

            var query = _context.QueueTokens
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .Include(x => x.Modality)
                .Include(x => x.Department)
                .Include(x => x.Status)
                .Where(x => x.QueueType == "Radiology" &&
                            x.QueueDate == today)
                .AsQueryable();

            // SEARCH

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(x =>
                    x.TokenNumber.Contains(searchText) ||
                    x.Patient.PatientName.Contains(searchText) ||
                    x.Doctor.FullName.Contains(searchText) ||
                    x.Modality.ModalityName.Contains(searchText));
            }

            // KPI COUNTS

            ViewBag.WaitingCount = await query.CountAsync(x => x.StatusId == 1);

            ViewBag.ScanningCount = await query.CountAsync(x => x.StatusId == 3);

            ViewBag.ReportingCount = await query.CountAsync(x => x.StatusId == 4);

            ViewBag.CompletedCount = await query.CountAsync(x => x.StatusId == 5);

            ViewBag.CriticalCount = await query.CountAsync(x => x.StatusId == 7);

            // MODALITY COUNTS

            ViewBag.CTCount = await query.CountAsync(x => x.ModalityId == 1);

            ViewBag.MRICount = await query.CountAsync(x => x.ModalityId == 2);

            ViewBag.XRayCount = await query.CountAsync(x => x.ModalityId == 3);

            ViewBag.USCount = await query.CountAsync(x => x.ModalityId == 4);

            // CURRENT STUDY

            var currentStudy = await query
                .Where(x => x.StatusId == 1 ||
                            x.StatusId == 3 ||
                            x.StatusId == 4)
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            ViewBag.CurrentStudy = currentStudy;

            if (currentStudy != null)
            {
                ViewBag.CurrentToken = currentStudy.TokenNumber;

                ViewBag.PatientName =
                    currentStudy.Patient?.PatientName ?? "N/A";

                ViewBag.Doctor =
                    currentStudy.Doctor?.FullName ?? "N/A";

                ViewBag.Modality =
                    currentStudy.Modality?.ModalityName ?? "N/A";

                ViewBag.Priority =
                    currentStudy.PriorityLevel == 1 ? "Normal" :
                    currentStudy.PriorityLevel == 2 ? "Urgent" :
                    currentStudy.PriorityLevel == 3 ? "Emergency" :
                    "Normal";
            }
            else
            {
                ViewBag.CurrentToken = "-";
                ViewBag.PatientName = "N/A";
                ViewBag.Doctor = "N/A";
                ViewBag.Modality = "N/A";
                ViewBag.Priority = "N/A";
            }

            // PAGINATION

            int totalRecords = await query.CountAsync();

            var worklist = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.TokenNumber,
                    PatientName = x.Patient.PatientName,
                    Doctor = x.Doctor.FullName,
                    Modality = x.Modality.ModalityName,
                    Status = x.Status.StatusName,
                    Priority =
                        x.PriorityLevel == 1 ? "Normal" :
                        x.PriorityLevel == 2 ? "Urgent" :
                        x.PriorityLevel == 3 ? "Emergency" :
                        "Normal",
                    WaitTime =
                        EF.Functions.DateDiffMinute(
                            x.IssuedTime,
                            DateTime.Now)
                })
                .ToListAsync();

            ViewBag.Worklist = worklist;

            ViewBag.CurrentPage = page;

            ViewBag.TotalPages =
                (int)Math.Ceiling(
                    totalRecords / (double)pageSize);

            ViewBag.SearchText = searchText;

            return View();
        }

        [Authorize(Roles = "RadiologyCounterStaff,Admin,CounterStaff")]

        public async Task<IActionResult> Counter()
        {
            var counterName = "";
            var username = User.Identity.Name;
            var currentUser = await _context.Users.Include(x => x.Department).Include(x => x.Role).FirstOrDefaultAsync(x => x.Username == username);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }
            bool isAdmin = currentUser.Role.RoleName == "Admin";
            // TODAY DATE
            var today = DateOnly.FromDateTime(DateTime.Today);
            // CURRENT TOKEN
            var currentTokenQuery = _context.QueueTokens.Include(x => x.Department).Include(x => x.Patient).Where(x => x.StatusId == 2 && x.QueueDate == today);
            if (!isAdmin)
            {
                currentTokenQuery = currentTokenQuery.Where(x => x.DepartmentId == currentUser.DepartmentId);
            }
            var currentToken = await currentTokenQuery.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
            // WAITING
            var waitingQuery = _context.QueueTokens.Include(x => x.Department).Include(x => x.Patient).Where(x => x.StatusId == 1 && x.QueueDate == today);
            if (!isAdmin)
            {
                waitingQuery = waitingQuery.Where(x => x.DepartmentId == currentUser.DepartmentId);
            }
            var waitingQueues = await waitingQuery.OrderBy(x => x.PriorityOrder).ThenBy(x => x.Id).ToListAsync();
            // COMPLETED
            var completedQuery = _context.QueueTokens.Include(x => x.Department).Include(x => x.Patient).Where(x => x.StatusId == 4 && x.QueueDate == today);
            if (!isAdmin)
            {
                completedQuery = completedQuery.Where(x => x.DepartmentId == currentUser.DepartmentId);
            }
            var completedQueues = await completedQuery.OrderByDescending(x => x.Id).Take(20).ToListAsync();
            // SKIPPED
            var skippedQuery = _context.QueueTokens.Include(x => x.Department).Include(x => x.Patient).Where(x => x.StatusId == 5 && x.QueueDate == today);

            if (!isAdmin)
            {
                skippedQuery = skippedQuery.Where(x => x.DepartmentId == currentUser.DepartmentId);
            }

            var skippedQueues = await skippedQuery.OrderByDescending(x => x.Id).Take(20).ToListAsync();
            var Macaddress = GetMacAddress();
            var terminal = await _context.Terminals.Include(t => t.Counter).FirstOrDefaultAsync(t => t.MacAddress == Macaddress && t.IsActive);
            //var counterName = terminal?.Counter?.CounterName;
            counterName = await _context.Counters.Where(x => x.Id == 2).Select(x => x.CounterName).FirstOrDefaultAsync();
            // VIEWBAG
            ViewBag.CurrentToken = currentToken;
            ViewBag.WaitingQueues = waitingQueues;
            ViewBag.CompletedQueues = completedQueues;
            ViewBag.SkippedQueues = skippedQueues;
            ViewBag.CalledCount = currentToken != null ? 1 : 0;
            ViewBag.WaitingCount = waitingQueues.Count;
            ViewBag.CompletedCount = completedQueues.Count;
            ViewBag.SkippedCount = skippedQueues.Count;
            ViewBag.Departments = await _context.Departments.Where(x => x.IsActive == true).ToListAsync();
            ViewBag.CounterName = counterName;
            return View();
        }


        // CALL NEXT

        [HttpPost]

        [Authorize(Roles = "Admin,RadiologyCounterStaff,CounterStaff")]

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

            // TODAY DATE
            var today = DateOnly.FromDateTime(DateTime.Today);

            // COMPLETE PREVIOUS TOKEN

            var previousToken = await _context.QueueTokens.Where(x => x.StatusId == 2 && x.DepartmentId == departmentId && x.QueueDate == today).OrderByDescending(x => x.Id).FirstOrDefaultAsync();

            if (previousToken != null)
            {
                previousToken.StatusId = 4;

                previousToken.CompletedTime = DateTime.Now;
            }

            // NEXT TOKEN

            var nextToken = await _context.QueueTokens.Where(x => x.StatusId == 1 && x.DepartmentId == departmentId && x.QueueDate == today).OrderBy(x => x.PriorityOrder).ThenBy(x => x.Id).FirstOrDefaultAsync();

            if (nextToken != null)
            {
                nextToken.StatusId = 2;

                nextToken.CalledTime = DateTime.Now;

                nextToken.ServiceStartTime = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            // REALTIME

            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return RedirectToAction("Counter");
        }

        // COMPLETE

        [HttpPost]

        public async Task<IActionResult> Complete()
        {
            var username = User.Identity.Name;

            var currentUser = await _context.Users.Include(x => x.Department).FirstOrDefaultAsync(x => x.Username == username);

            if (currentUser == null)
            {
                return RedirectToAction(
                    "Counter");
            }

            int? departmentId =
                currentUser.DepartmentId;

            // TODAY DATE
            var today = DateOnly.FromDateTime(DateTime.Today);

            var token = await _context.QueueTokens.Where(x => x.StatusId == 2 && x.DepartmentId == departmentId && x.QueueDate == today).OrderByDescending(x => x.Id).FirstOrDefaultAsync();

            if (token != null)
            {
                token.StatusId = 4;

                token.CompletedTime = DateTime.Now;

                await _context.SaveChangesAsync();

                await _hubContext.Clients.All.SendAsync("QueueUpdated");
            }

            return RedirectToAction("Counter");
        }

        // SKIP

        [HttpPost]

        public async Task<IActionResult> Skip()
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

            // TODAY DATE
            var today = DateOnly.FromDateTime(DateTime.Today);

            var token = await _context.QueueTokens.Where(x => x.StatusId == 2 && x.DepartmentId == departmentId && x.QueueDate == today).OrderByDescending(x => x.Id).FirstOrDefaultAsync();

            if (token != null)
            {
                token.StatusId = 5;

                token.MissedDateTime = DateTime.Now;

                await _context.SaveChangesAsync();

                await _hubContext.Clients.All.SendAsync("QueueUpdated");
            }

            return RedirectToAction("Counter");
        }

        // TRANSFER QUEUE

        [HttpPost]

        public async Task<IActionResult> TransferQueue(int tokenId, int departmentId)
        {
            var queuetype = "";
            if (departmentId == 19)
            {
                queuetype = "Radiology";
            }
            var token = await _context.QueueTokens.FirstOrDefaultAsync(x => x.Id == tokenId);

            if (token == null)
            {
                return RedirectToAction("Counter");
            }

            token.DepartmentId = departmentId;

            token.StatusId = 1;
            token.CounterId = 7;

            token.CalledTime = null;
            token.QueueType = queuetype ?? "";
            token.ServiceStartTime = null;

            token.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return RedirectToAction("Counter");
        }

        // =====================================
        // GENERATE TOKEN - GET
        // =====================================


        private async Task LoadDropdowns()
        {
            ViewBag.Patients = await _context.Patients.Where(static x => (bool)x.IsActive == true).OrderBy(x => x.PatientName).ToListAsync();
            ViewBag.Departments = await _context.Departments.Where(x => x.IsActive == true).OrderBy(x => x.DepartmentName).ToListAsync();
            ViewBag.Doctors = await _context.Doctors.Where(x => x.IsActive == true).OrderBy(x => x.FullName).ToListAsync();
            ViewBag.Modalities = await _context.Modalities.Where(x => x.IsActive == true).OrderBy(x => x.ModalityName).ToListAsync();
            ViewBag.Priorities = await _context.Priorities.Where(x => x.IsActive == true).OrderBy(x => x.PriorityName).ToListAsync();
            ViewBag.Counters = await _context.Counters.Where(x => x.IsActive == true).OrderBy(x => x.Id).ToListAsync();
        }

        private async Task LoadDashboardCounts()
        {
            var today =
                DateOnly.FromDateTime(
                    DateTime.Today);

            ViewBag.TodayCount =
                await _context.QueueTokens

                    .CountAsync(x =>
                        x.QueueDate == today);

            ViewBag.WaitingCount =
                await _context.QueueTokens

                    .CountAsync(x =>
                        x.StatusId == 1
                        &&
                        x.QueueDate == today);

            ViewBag.ScanningCount =
                await _context.QueueTokens

                    .CountAsync(x =>
                        x.StatusId == 3
                        &&
                        x.QueueDate == today);

            ViewBag.ReportingCount =
                await _context.QueueTokens

                    .CountAsync(x =>
                        x.StatusId == 4
                        &&
                        x.QueueDate == today);

            ViewBag.CompletedCount =
                await _context.QueueTokens

                    .CountAsync(x =>
                        x.StatusId == 5
                        &&
                        x.QueueDate == today);

            ViewBag.CriticalCount =
                await _context.QueueTokens

                    .CountAsync(x =>
                        x.PriorityLevel == 7
                        &&
                        x.QueueDate == today);
        }

        [HttpGet]

        public async Task<IActionResult> Generate()
        {
            await LoadDropdowns();

            await LoadDashboardCounts();

            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Generate(QueueToken model)
        {

            if (model.DepartmentId == null)
            {
                return Content("DepartmentId missing");
            }
            if (model.PatientId == null)
            {
                return Content("PatientId missing");
            }
            if (model.StatusId == null)
            {
                model.StatusId = 1;
            }
            model.QueueDate = DateOnly.FromDateTime(DateTime.Now);
            var today = DateOnly.FromDateTime(DateTime.Today);
            string tokenNumber = "";
            // RADIOLOGY TOKEN
            if (model.QueueType == "Radiology")
            {
                var modality = await _context.Modalities.FirstOrDefaultAsync(x => x.Id == model.ModalityId);
                var lastToken = await _context.QueueTokens.Where(x => x.QueueDate == today && x.ModalityId == model.ModalityId).OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                int nextNumber = 1;
                if (lastToken != null)
                {
                    var digits = Regex.Match(lastToken.TokenNumber, @"\d+").Value;
                    if (!string.IsNullOrEmpty(digits))
                    {
                        nextNumber = int.Parse(digits) + 1;
                    }
                }
                tokenNumber = $"{modality.Prefix}" + $"{nextNumber.ToString("D3")}";
            }
            // NORMAL TOKEN
            else
            {
                var department = await _context.Departments.FirstOrDefaultAsync(x => x.Id == model.DepartmentId);
                string prefix = department.DepartmentName.Substring(0, 1).ToUpper();
                var lastToken = await _context.QueueTokens.Where(x => x.QueueDate == today && x.DepartmentId == model.DepartmentId).OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                int nextNumber = 1;
                if (lastToken != null)
                {
                    var digits = Regex.Match(lastToken.TokenNumber, @"\d+").Value;
                    if (!string.IsNullOrEmpty(digits))
                    {
                        nextNumber = int.Parse(digits) + 1;
                    }
                }
                tokenNumber = $"{prefix}" + $"{nextNumber.ToString("D3")}";
            }
            // SAVE TOKEN
            model.DepartmentId = model.DepartmentId;
            model.TokenNumber = tokenNumber;
            model.QueueDate = today;
            model.IssuedTime = DateTime.Now;
            model.StatusId = 1;
            model.CreatedDate = DateTime.Now;
            _context.QueueTokens.Add(model);
            await _context.SaveChangesAsync();
            // SIGNALR
            await _hubContext.Clients.All.SendAsync("RefreshQueue");
            TempData["Success"] = $"Generated : {tokenNumber}";
            TempData["GeneratedToken"] = tokenNumber;
            // RELOAD DROPDOWNS
            await LoadDropdowns();
            // RELOAD DASHBOARD
            await LoadDashboardCounts();
            return View(model);
        }




        // =====================================
        // QUEUE LIST
        // =====================================

        [Authorize(Roles = "Admin,Reception,CounterStaff")]

        public async Task<IActionResult> List(string? search, int? departmentId, int? statusId)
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


        [HttpGet]

        public async Task<IActionResult> GetCounterData()
        {
            var username = User.Identity.Name;
            int roleid = Convert.ToInt32(User.FindFirst("RoleId")?.Value);
            var currentUser = await _context.Users.Include(x => x.Department).FirstOrDefaultAsync(x => x.Username == username);
            if (currentUser == null)
            {
                return Json(new { success = false });
            }
            int? departmentId = currentUser.DepartmentId;
            // TODAY
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (roleid == 1)
            {
                // ============================
                // CURRENT TOKEN
                // ============================
                var currentToken = await _context.QueueTokens.Include(x => x.Department).Where(x => x.StatusId == 2 && x.QueueDate == today).OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                // ============================
                // WAITING QUEUES
                // ============================
                var waitingQueues = await _context.QueueTokens.Include(x => x.Department).Where(x => x.StatusId == 1 && x.QueueDate == today).OrderBy(x => x.Id).Take(10).ToListAsync();
                // ============================
                // COMPLETED QUEUES
                // ============================
                var completedQueues = await _context.QueueTokens.Include(x => x.Department).Where(x => x.StatusId == 4 && x.QueueDate == today).OrderByDescending(x => x.Id).Take(10).ToListAsync();
                // ============================
                // SKIPPED QUEUES
                // ============================
                var skippedQueues = await _context.QueueTokens.Include(x => x.Department).Where(x => x.StatusId == 5 && x.QueueDate == today).OrderByDescending(x => x.Id).Take(10).ToListAsync();

                // ============================
                // RETURN JSON
                // ============================
                return Json(new
                {
                    currentToken = currentToken != null ? currentToken.TokenNumber : "No Active Token",
                    currentDepartment = currentToken != null ? currentToken.Department.DepartmentName : "",
                    waitingCount = waitingQueues.Count,
                    calledCount = currentToken != null ? 1 : 0,
                    completedCount = completedQueues.Count,
                    skippedCount = skippedQueues.Count,
                    // WAITING TABLE
                    waitingTable =
                        string.Join("", waitingQueues.Select(x =>
                                $"<tr>" +
                                $"<td><strong>{x.TokenNumber}</strong></td>" +
                                $"<td>{x.Department.DepartmentName}</td>" +
                                $"<td>{x.IssuedTime:hh:mm tt}</td>" +
                                $"</tr>"
                            )),
                    // COMPLETED TABLE
                    completedTable =
                        string.Join("",
                            completedQueues.Select(x =>

                                $"<tr>" +
                                $"<td>{x.TokenNumber}</td>" +
                                $"<td>{x.Department.DepartmentName}</td>" +
                                $"<td>{x.CompletedTime:hh:mm tt}</td>" +
                                $"</tr>"
                            )),
                    // SKIPPED TABLE
                    skippedTable =
                        string.Join("",
                            skippedQueues.Select(x =>
                                $"<tr>" +
                                $"<td>{x.TokenNumber}</td>" +
                                $"<td>{x.Department.DepartmentName}</td>" +
                                $"<td><span class='badge bg-danger'>Skipped</span></td>" +
                                $"<td>" +
                                $"<form method='post' action='/Queue/RecallSkipped'>" +
                                $"<input type='hidden' name='tokenId' value='{x.Id}' />" +
                                $"<button type='submit' class='btn btn-warning btn-sm'>" +
                                $"<i class='bi bi-arrow-repeat'></i> Recall" +
                                $"</button>" +
                                $"</form>" +
                                $"</td>" +
                                $"</tr>"
                            ))
                });
            }
            else
            {
                // ============================
                // CURRENT TOKEN
                // ============================
                var currentToken = await _context.QueueTokens.Include(x => x.Department).Where(x => x.StatusId == 2 && x.QueueDate == today && x.DepartmentId == departmentId).OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                // ============================
                // WAITING QUEUES
                // ============================
                var waitingQueues = await _context.QueueTokens.Include(x => x.Department).Where(x => x.StatusId == 1 && x.QueueDate == today && x.DepartmentId == departmentId).OrderBy(x => x.Id).Take(10).ToListAsync();
                // ============================
                // COMPLETED QUEUES
                // ============================
                var completedQueues = await _context.QueueTokens.Include(x => x.Department).Where(x => x.StatusId == 4 && x.QueueDate == today && x.DepartmentId == departmentId).OrderByDescending(x => x.Id).Take(10).ToListAsync();
                // ============================
                // SKIPPED QUEUES
                // ============================
                var skippedQueues = await _context.QueueTokens.Include(x => x.Department).Where(x => x.StatusId == 5 && x.QueueDate == today && x.DepartmentId == departmentId).OrderByDescending(x => x.Id).Take(10).ToListAsync();

                // ============================
                // RETURN JSON
                // ============================
                return Json(new
                {
                    currentToken = currentToken != null ? currentToken.TokenNumber : "No Active Token",
                    currentDepartment = currentToken != null ? currentToken.Department.DepartmentName : "",
                    waitingCount = waitingQueues.Count,
                    calledCount = currentToken != null ? 1 : 0,
                    completedCount = completedQueues.Count,
                    skippedCount = skippedQueues.Count,
                    // WAITING TABLE
                    waitingTable =
                        string.Join("", waitingQueues.Select(x =>
                                $"<tr>" +
                                $"<td><strong>{x.TokenNumber}</strong></td>" +
                                $"<td>{x.Department.DepartmentName}</td>" +
                                $"<td>{x.IssuedTime:hh:mm tt}</td>" +
                                $"</tr>"
                            )),
                    // COMPLETED TABLE
                    completedTable =
                        string.Join("",
                            completedQueues.Select(x =>

                                $"<tr>" +
                                $"<td>{x.TokenNumber}</td>" +
                                $"<td>{x.Department.DepartmentName}</td>" +
                                $"<td>{x.CompletedTime:hh:mm tt}</td>" +
                                $"</tr>"
                            )),
                    // SKIPPED TABLE
                    skippedTable =
                        string.Join("",
                            skippedQueues.Select(x =>
                                $"<tr>" +
                                $"<td>{x.TokenNumber}</td>" +
                                $"<td>{x.Department.DepartmentName}</td>" +
                                $"<td><span class='badge bg-danger'>Skipped</span></td>" +
                                $"<td>" +
                                $"<form method='post' action='/Queue/RecallSkipped'>" +
                                $"<input type='hidden' name='tokenId' value='{x.Id}' />" +
                                $"<button type='submit' class='btn btn-warning btn-sm'>" +
                                $"<i class='bi bi-arrow-repeat'></i> Recall" +
                                $"</button>" +
                                $"</form>" +
                                $"</td>" +
                                $"</tr>"
                            ))
                });
            }
        }

        [HttpPost]

        public async Task<IActionResult> RecallSkipped(int tokenId)
        {
            var username =
                User.Identity.Name;

            var currentUser =
                await _context.Users

                    .FirstOrDefaultAsync(x =>
                        x.Username == username);

            if (currentUser == null)
            {
                return RedirectToAction(
                    "Counter");
            }

            // FIND TOKEN

            var token =
                await _context.QueueTokens

                    .FirstOrDefaultAsync(x =>
                        x.Id == tokenId);

            if (token == null)
            {
                return RedirectToAction(
                    "Counter");
            }


            // DETERMINE ASSIGNED COUNTER FROM MAPPING TABLE
            var counterMapping = await _context.CounterUsers
                .FirstOrDefaultAsync(cu => cu.UserId == currentUser.Id);

            int? assignedCounterId = counterMapping?.CounterId;

            // RESET CURRENT ACTIVE TOKEN

            var activeToken =
                await _context.QueueTokens

                    .Where(x =>

                        x.StatusId == 2

                        &&

                        x.CounterId ==
                        assignedCounterId

                        &&

                        x.UsedBy ==
                        currentUser.Id)

                    .FirstOrDefaultAsync();

            if (activeToken != null)
            {
                activeToken.StatusId = 4;
            }


            // RECALL SKIPPED TOKEN

            token.StatusId = 2;

            token.CounterId = token.CounterId;

            token.UsedBy =
                currentUser.Id;

            token.CalledTime =
                DateTime.Now;

            await _context.SaveChangesAsync();

            // SIGNALR

            await _hubContext.Clients.All
                .SendAsync("QueueUpdated");

            TempData["Success"] =
                "Skipped queue recalled";

            return RedirectToAction(
                "Counter");
        }


        public static string GetMacAddress()
        {
            var nic = NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(n =>
                    n.OperationalStatus == OperationalStatus.Up &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Loopback);

            if (nic == null)
                return string.Empty;

            return string.Join("-",
                nic.GetPhysicalAddress()
                   .GetAddressBytes()
                   .Select(b => b.ToString("X2")));
        }


        // =========================
        // START SCAN
        // =========================

        [HttpPost]

        public async Task<IActionResult> StartScan(int tokenId)
        {
            var queue =
                await _context.QueueTokens
                    .FirstOrDefaultAsync(x =>
                        x.Id == tokenId);

            if (queue == null)
            {
                return RedirectToAction(
                    "RadiologyCounter");
            }

            queue.StatusId = 3;

            queue.ScanStartTime =
                DateTime.Now;

            await _context.SaveChangesAsync();

            // SIGNALR

            await _hubContext
                .Clients
                .All
                .SendAsync("QueueUpdated");

            return RedirectToAction(
                "RadiologyCounter");
        }

        // =========================
        // MOVE TO REPORTING
        // =========================

        [HttpPost]

        public async Task<IActionResult> MoveToReporting(int tokenId)
        {
            var queue =
                await _context.QueueTokens
                    .FirstOrDefaultAsync(x =>
                        x.Id == tokenId);

            if (queue == null)
            {
                return RedirectToAction(
                    "RadiologyCounter");
            }

            queue.StatusId = 4;

            queue.ReportingStartTime =
                DateTime.Now;

            await _context.SaveChangesAsync();

            // SIGNALR

            await _hubContext
                .Clients
                .All
                .SendAsync("QueueUpdated");

            return RedirectToAction(
                "RadiologyCounter");
        }

        // =========================
        // COMPLETE REPORT
        // =========================

        [HttpPost]

        public async Task<IActionResult> CompleteReport(int tokenId)
        {
            var queue =
                await _context.QueueTokens
                    .FirstOrDefaultAsync(x =>
                        x.Id == tokenId);

            if (queue == null)
            {
                return RedirectToAction(
                    "RadiologyCounter");
            }

            queue.StatusId = 5;

            queue.ReportCompletedTime =
                DateTime.Now;

            await _context.SaveChangesAsync();

            // SIGNALR

            await _hubContext
                .Clients
                .All
                .SendAsync("QueueUpdated");

            return RedirectToAction(
                "RadiologyCounter");
        }

        // =========================
        // MARK CRITICAL
        // =========================

        [HttpPost]

        public async Task<IActionResult> MarkCritical(int tokenId)
        {
            var queue =
                await _context.QueueTokens
                    .FirstOrDefaultAsync(x =>
                        x.Id == tokenId);

            if (queue == null)
            {
                return RedirectToAction(
                    "RadiologyCounter");
            }

            queue.StatusId = 7;

            queue.CriticalMarkedTime =
                DateTime.Now;

            await _context.SaveChangesAsync();

            // SIGNALR

            await _hubContext
                .Clients
                .All
                .SendAsync("QueueUpdated");

            return RedirectToAction(
                "RadiologyCounter");
        }



    }
}
