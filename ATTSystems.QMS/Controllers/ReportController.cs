using ATTSystems.QMS.Data;
using ATTSystems.QMS.Models;
using ATTSystems.QMS.ViewModels;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReportController> _logger;

        public ReportController(ApplicationDbContext context, ILogger<ReportController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ============================================
        // MAIN DASHBOARD - INDEX
        // ============================================      

        public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate, int? departmentId, int? statusId)
        {
            try
            {
                var from = fromDate ?? DateTime.Today.AddDays(-30);
                var to = toDate ?? DateTime.Today;
                var roleIdClaim = User.FindFirst("RoleId")?.Value;
                int roleId = string.IsNullOrEmpty(roleIdClaim) ? 0 : Convert.ToInt32(roleIdClaim);

                var baseQuery = _context.QueueTokens.Where(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date);
                if (roleId == 1)
                {
                    // Admin: See all departments
                    // No additional filter needed
                }
                else
                {
                    // Non-admin: Only see their department
                    if (departmentId.HasValue && departmentId.Value > 0)
                    {
                        baseQuery = baseQuery.Where(x => x.DepartmentId == departmentId.Value);
                    }
                    else
                    {
                        // Get user's department from claims
                        var deptIdClaim = User.FindFirst("DeptId")?.Value;
                        if (!string.IsNullOrEmpty(deptIdClaim))
                        {
                            int userDeptId = Convert.ToInt32(deptIdClaim);
                            baseQuery = baseQuery.Where(x => x.DepartmentId == userDeptId);
                        }
                    }
                }

                // ============================================
                // KPI COUNTS - Use FILTERED query when status filter is applied
                // ============================================
                IQueryable<QueueToken> kpiQuery = baseQuery;

                // Apply status filter to KPI query if provided
                if (statusId.HasValue && statusId.Value > 0)
                {
                    kpiQuery = kpiQuery.Where(x => x.StatusId == statusId.Value);
                }

                // KPI counts from the filtered query
                var totalTokens = await kpiQuery.CountAsync();
                var waitingCount = await kpiQuery.CountAsync(x => x.StatusId == 1);
                var calledCount = await kpiQuery.CountAsync(x => x.StatusId == 2);
                var scanningCount = await kpiQuery.CountAsync(x => x.StatusId == 3);
                var reportingCount = await kpiQuery.CountAsync(x => x.StatusId == 4);
                var completedCount = await kpiQuery.CountAsync(x => x.StatusId == 5);
                var skippedCount = await kpiQuery.CountAsync(x => x.StatusId == 6);
                var criticalCount = await kpiQuery.CountAsync(x => x.StatusId == 7);

                // ============================================
                // FETCH DATA - Use the same filtered query
                // ============================================
                var queueData = await kpiQuery
                    .Include(x => x.Department)
                    .Include(x => x.Service)
                    .Include(x => x.Patient)
                    .Include(x => x.Status)
                    .Include(x => x.Counter)
                    .Include(x => x.Modality)
                    .Include(x => x.Doctor)
                    .ToListAsync();

                // ============================================
                // DEPARTMENT REPORT - Based on filtered data
                // ============================================
                var departmentReport = queueData
                    .Where(x => x.Department != null)
                    .GroupBy(x => new { x.DepartmentId, x.Department.DepartmentName })
                    .Select(g => new DepartmentReportViewModel
                    {
                        DepartmentId = g.Key.DepartmentId,
                        DepartmentName = g.Key.DepartmentName,
                        Total = g.Count(),
                        Waiting = g.Count(x => x.StatusId == 1),
                        Called = g.Count(x => x.StatusId == 2),
                        Scanning = g.Count(x => x.StatusId == 3),
                        Reporting = g.Count(x => x.StatusId == 4),
                        Completed = g.Count(x => x.StatusId == 5),
                        Skipped = g.Count(x => x.StatusId == 6),
                        Critical = g.Count(x => x.StatusId == 7),
                        AvgWaitTime = g.Where(x => x.StatusId == 5 && x.CalledTime.HasValue)
                            .Select(x => (x.CalledTime.Value - x.IssuedTime).TotalMinutes)
                            .DefaultIfEmpty(0)
                            .Average()
                    })
                    .OrderByDescending(x => x.Total)
                    .ToList();

                // ... rest of your reports (serviceReport, counterReport, etc.) ...

                // ============================================
                // BOTTLENECKS - Use UNFILTERED query for bottlenecks
                // ============================================
                var allQueueData = await baseQuery
                    .Include(x => x.Department)
                    .Include(x => x.Patient)
                    .Include(x => x.Status)
                    .ToListAsync();

                var bottlenecks = allQueueData
                    .Where(x => x.StatusId == 1 && x.Department != null)
                    .GroupBy(x => x.Department)
                    .Where(g => g.Count() > 5)
                    .Select(g => new BottleneckViewModel
                    {
                        DepartmentId = g.Key.Id,
                        DepartmentName = g.Key.DepartmentName,
                        WaitingCount = g.Count(),
                        AvgWaitTime = Math.Round(g.Average(x => (DateTime.Now - x.IssuedTime).TotalMinutes), 1),
                        CriticalCount = g.Count(x => x.StatusId == 7 || x.PriorityType == "Emergency")
                    })
                    .OrderByDescending(x => x.WaitingCount)
                    .ToList();

                // ============================================
                // RECENT QUEUES - Based on filtered data
                // ============================================
                var recentQueues = queueData
                    .OrderByDescending(x => x.Id)
                    .Take(50)
                    .ToList();

                // ... rest of your code (averages, etc.) ...

                // ============================================
                // ASSIGN ALL DATA TO VIEWBAG
                // ============================================
                ViewBag.TotalTokens = totalTokens;
                ViewBag.WaitingCount = waitingCount;
                ViewBag.CalledCount = calledCount;
                ViewBag.ScanningCount = scanningCount;
                ViewBag.ReportingCount = reportingCount;
                ViewBag.CompletedCount = completedCount;
                ViewBag.SkippedCount = skippedCount;
                ViewBag.CriticalCount = criticalCount;

                ViewBag.ServingCount = scanningCount;
                ViewBag.DepartmentReport = departmentReport;
                ViewBag.RecentQueues = recentQueues;
                ViewBag.Bottlenecks = bottlenecks;

                // ... rest of your ViewBag assignments ...

                ViewBag.FromDate = from.ToString("yyyy-MM-dd");
                ViewBag.ToDate = to.ToString("yyyy-MM-dd");
                ViewBag.SelectedDepartmentId = departmentId;
                ViewBag.SelectedStatusId = statusId;

                var departments = await _context.Departments
                    .Where(d => d.IsActive)
                    .OrderBy(d => d.DepartmentName)
                    .ToListAsync();

                var statuses = await _context.QueueStatuses
                    .OrderBy(s => s.Id)
                    .ToListAsync();

                ViewBag.Departments = departments;
                ViewBag.Statuses = statuses;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Reports Dashboard");

                ViewBag.ErrorMessage = "An error occurred while loading the dashboard: " + ex.Message;
                ViewBag.FromDate = (fromDate ?? DateTime.Today.AddDays(-30)).ToString("yyyy-MM-dd");
                ViewBag.ToDate = (toDate ?? DateTime.Today).ToString("yyyy-MM-dd");
                ViewBag.Departments = await _context.Departments.Where(d => d.IsActive).ToListAsync();
                ViewBag.Statuses = await _context.QueueStatuses.ToListAsync();

                return View();
            }
        }



        //public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate, int? departmentId, int? statusId)
        //{
        //    try
        //    {
        //        var from = fromDate ?? DateTime.Today.AddDays(-30);
        //        var to = toDate ?? DateTime.Today;

        //        // Base query with date filter
        //        var baseQuery = _context.QueueTokens.Where(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date);

        //        // Apply department filter if provided
        //        if (departmentId.HasValue && departmentId.Value > 0)
        //        {
        //            baseQuery = baseQuery.Where(x => x.DepartmentId == departmentId.Value);
        //        }

        //        // ============================================
        //        // KPI COUNTS - Use FILTERED query when status filter is applied
        //        // ============================================
        //        IQueryable<QueueToken> kpiQuery = baseQuery;

        //        // Apply status filter to KPI query if provided
        //        if (statusId.HasValue && statusId.Value > 0)
        //        {
        //            kpiQuery = kpiQuery.Where(x => x.StatusId == statusId.Value);
        //        }

        //        // KPI counts from the filtered query
        //        var totalTokens = await kpiQuery.CountAsync();
        //        var waitingCount = await kpiQuery.CountAsync(x => x.StatusId == 1);
        //        var calledCount = await kpiQuery.CountAsync(x => x.StatusId == 2);
        //        var scanningCount = await kpiQuery.CountAsync(x => x.StatusId == 3);
        //        var reportingCount = await kpiQuery.CountAsync(x => x.StatusId == 4);
        //        var completedCount = await kpiQuery.CountAsync(x => x.StatusId == 5);
        //        var skippedCount = await kpiQuery.CountAsync(x => x.StatusId == 6);
        //        var criticalCount = await kpiQuery.CountAsync(x => x.StatusId == 7);

        //        // ============================================
        //        // FETCH DATA - Use the same filtered query
        //        // ============================================
        //        var queueData = await kpiQuery
        //            .Include(x => x.Department)
        //            .Include(x => x.Service)
        //            .Include(x => x.Patient)
        //            .Include(x => x.Status)
        //            .Include(x => x.Counter)
        //            .Include(x => x.Modality)
        //            .Include(x => x.Doctor)
        //            .ToListAsync();

        //        // ============================================
        //        // DEPARTMENT REPORT - Based on filtered data
        //        // ============================================
        //        var departmentReport = queueData
        //            .Where(x => x.Department != null)
        //            .GroupBy(x => new { x.DepartmentId, x.Department.DepartmentName })
        //            .Select(g => new DepartmentReportViewModel
        //            {
        //                DepartmentId = g.Key.DepartmentId,
        //                DepartmentName = g.Key.DepartmentName,
        //                Total = g.Count(),
        //                Waiting = g.Count(x => x.StatusId == 1),
        //                Called = g.Count(x => x.StatusId == 2),
        //                Scanning = g.Count(x => x.StatusId == 3),
        //                Reporting = g.Count(x => x.StatusId == 4),
        //                Completed = g.Count(x => x.StatusId == 5),
        //                Skipped = g.Count(x => x.StatusId == 6),
        //                Critical = g.Count(x => x.StatusId == 7),
        //                AvgWaitTime = g.Where(x => x.StatusId == 5 && x.CalledTime.HasValue)
        //                    .Select(x => (x.CalledTime.Value - x.IssuedTime).TotalMinutes)
        //                    .DefaultIfEmpty(0)
        //                    .Average()
        //            })
        //            .OrderByDescending(x => x.Total)
        //            .ToList();

        //        // ... rest of your reports (serviceReport, counterReport, etc.) ...

        //        // ============================================
        //        // BOTTLENECKS - Use UNFILTERED query for bottlenecks
        //        // ============================================
        //        var allQueueData = await baseQuery
        //            .Include(x => x.Department)
        //            .Include(x => x.Patient)
        //            .Include(x => x.Status)
        //            .ToListAsync();

        //        var bottlenecks = allQueueData
        //            .Where(x => x.StatusId == 1 && x.Department != null)
        //            .GroupBy(x => x.Department)
        //            .Where(g => g.Count() > 5)
        //            .Select(g => new BottleneckViewModel
        //            {
        //                DepartmentId = g.Key.Id,
        //                DepartmentName = g.Key.DepartmentName,
        //                WaitingCount = g.Count(),
        //                AvgWaitTime = Math.Round(g.Average(x => (DateTime.Now - x.IssuedTime).TotalMinutes), 1),
        //                CriticalCount = g.Count(x => x.StatusId == 7 || x.PriorityType == "Emergency")
        //            })
        //            .OrderByDescending(x => x.WaitingCount)
        //            .ToList();

        //        // ============================================
        //        // RECENT QUEUES - Based on filtered data
        //        // ============================================
        //        var recentQueues = queueData
        //            .OrderByDescending(x => x.Id)
        //            .Take(50)
        //            .ToList();

        //        // ... rest of your code (averages, etc.) ...

        //        // ============================================
        //        // ASSIGN ALL DATA TO VIEWBAG
        //        // ============================================
        //        ViewBag.TotalTokens = totalTokens;
        //        ViewBag.WaitingCount = waitingCount;
        //        ViewBag.CalledCount = calledCount;
        //        ViewBag.ScanningCount = scanningCount;
        //        ViewBag.ReportingCount = reportingCount;
        //        ViewBag.CompletedCount = completedCount;
        //        ViewBag.SkippedCount = skippedCount;
        //        ViewBag.CriticalCount = criticalCount;

        //        ViewBag.ServingCount = scanningCount;
        //        ViewBag.DepartmentReport = departmentReport;
        //        ViewBag.RecentQueues = recentQueues;
        //        ViewBag.Bottlenecks = bottlenecks;

        //        // ... rest of your ViewBag assignments ...

        //        ViewBag.FromDate = from.ToString("yyyy-MM-dd");
        //        ViewBag.ToDate = to.ToString("yyyy-MM-dd");
        //        ViewBag.SelectedDepartmentId = departmentId;
        //        ViewBag.SelectedStatusId = statusId;

        //        var departments = await _context.Departments
        //            .Where(d => d.IsActive)
        //            .OrderBy(d => d.DepartmentName)
        //            .ToListAsync();

        //        var statuses = await _context.QueueStatuses
        //            .OrderBy(s => s.Id)
        //            .ToListAsync();

        //        ViewBag.Departments = departments;
        //        ViewBag.Statuses = statuses;

        //        return View();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading Reports Dashboard");

        //        ViewBag.ErrorMessage = "An error occurred while loading the dashboard: " + ex.Message;
        //        ViewBag.FromDate = (fromDate ?? DateTime.Today.AddDays(-30)).ToString("yyyy-MM-dd");
        //        ViewBag.ToDate = (toDate ?? DateTime.Today).ToString("yyyy-MM-dd");
        //        ViewBag.Departments = await _context.Departments.Where(d => d.IsActive).ToListAsync();
        //        ViewBag.Statuses = await _context.QueueStatuses.ToListAsync();

        //        return View();
        //    }
        //}

        public async Task<IActionResult> ExportExcel(DateTime? fromDate, DateTime? toDate)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-30);
            var to = toDate ?? DateTime.Today;

            var queues = await _context.QueueTokens
                .Include(x => x.Department)
                .Include(x => x.Service)
                .Include(x => x.Patient)
                .Include(x => x.Status)
                .Include(x => x.Modality)
                .Include(x => x.Doctor)
                .Where(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                // ============================================
                // MAIN DATA SHEET
                // ============================================
                var dataSheet = workbook.Worksheets.Add("Queue Data");
                dataSheet.Cell(1, 1).Value = "Queue Report";
                dataSheet.Cell(1, 1).Style.Font.Bold = true;
                dataSheet.Cell(1, 1).Style.Font.FontSize = 16;
                dataSheet.Range(1, 1, 1, 8).Merge();

                // Headers
                int headerRow = 3;
                var headers = new[] {
     "Token",
     "Patient",
     "Department",
     "Modality",
     "Status",
     "Priority",
     "Issued Time",
     "Completed Time"
 };
                for (int i = 0; i < headers.Length; i++)
                {
                    dataSheet.Cell(headerRow, i + 1).Value = headers[i];
                    dataSheet.Cell(headerRow, i + 1).Style.Font.Bold = true;
                    dataSheet.Cell(headerRow, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                // Data
                int row = headerRow + 1;
                foreach (var item in queues)
                {
                    dataSheet.Cell(row, 1).Value = item.TokenNumber;
                    dataSheet.Cell(row, 2).Value = item.Patient?.PatientName ?? "N/A";
                    dataSheet.Cell(row, 3).Value = item.Department?.DepartmentName ?? "N/A";
                    dataSheet.Cell(row, 4).Value = item.Modality != null ? $"{item.Modality.ModalityCode} - {item.Modality.ModalityName}" : "N/A";
                    dataSheet.Cell(row, 5).Value = item.Status?.StatusName ?? "Unknown";
                    dataSheet.Cell(row, 6).Value = item.PriorityType ?? "Normal";
                    dataSheet.Cell(row, 7).Value = item.IssuedTime.ToString("dd-MM-yyyy HH:mm");
                    dataSheet.Cell(row, 8).Value = item.CompletedTime?.ToString("dd-MM-yyyy HH:mm") ?? "N/A";
                    row++;
                }

                dataSheet.Columns().AdjustToContents();

                // ============================================
                // SUMMARY SHEET
                // ============================================
                var summarySheet = workbook.Worksheets.Add("Summary");
                summarySheet.Cell(1, 1).Value = "KPI Summary";
                summarySheet.Cell(1, 1).Style.Font.Bold = true;
                summarySheet.Cell(1, 1).Style.Font.FontSize = 14;

                var kpis = new[]
                {
     new { Metric = "Total Tokens", Value = queues.Count },
     new { Metric = "Waiting", Value = queues.Count(x => x.StatusId == 1) },
     new { Metric = "Called", Value = queues.Count(x => x.StatusId == 2) },
     new { Metric = "Scanning", Value = queues.Count(x => x.StatusId == 3) },
     new { Metric = "Reporting", Value = queues.Count(x => x.StatusId == 4) },
     new { Metric = "Completed", Value = queues.Count(x => x.StatusId == 5) },
     new { Metric = "Skipped", Value = queues.Count(x => x.StatusId == 6) },
     new { Metric = "Critical", Value = queues.Count(x => x.StatusId == 7) }
 };

                int kpiRow = 3;
                foreach (var kpi in kpis)
                {
                    summarySheet.Cell(kpiRow, 1).Value = kpi.Metric;
                    summarySheet.Cell(kpiRow, 2).Value = kpi.Value;
                    kpiRow++;
                }

                summarySheet.Columns().AdjustToContents();

                // ============================================
                // DEPARTMENT ANALYSIS SHEET
                // ============================================
                var deptSheet = workbook.Worksheets.Add("Department Analysis");
                deptSheet.Cell(1, 1).Value = "Department-wise Analysis";
                deptSheet.Cell(1, 1).Style.Font.Bold = true;
                deptSheet.Cell(1, 1).Style.Font.FontSize = 14;

                var deptHeaders = new[] {
     "Department",
     "Total",
     "Waiting",
     "Called",
     "Scanning",
     "Reporting",
     "Completed",
     "Skipped",
     "Critical"
 };
                for (int i = 0; i < deptHeaders.Length; i++)
                {
                    deptSheet.Cell(3, i + 1).Value = deptHeaders[i];
                    deptSheet.Cell(3, i + 1).Style.Font.Bold = true;
                    deptSheet.Cell(3, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                var deptData = await _context.QueueTokens
                    .Where(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date)
                    .Include(x => x.Department)
                    .Where(x => x.Department != null)
                    .GroupBy(x => x.Department.DepartmentName)
                    .Select(g => new
                    {
                        Department = g.Key,
                        Total = g.Count(),
                        Waiting = g.Count(x => x.StatusId == 1),
                        Called = g.Count(x => x.StatusId == 2),
                        Scanning = g.Count(x => x.StatusId == 3),
                        Reporting = g.Count(x => x.StatusId == 4),
                        Completed = g.Count(x => x.StatusId == 5),
                        Skipped = g.Count(x => x.StatusId == 6),
                        Critical = g.Count(x => x.StatusId == 7)
                    })
                    .OrderByDescending(x => x.Total)
                    .ToListAsync();

                int deptRow = 4;
                foreach (var item in deptData)
                {
                    deptSheet.Cell(deptRow, 1).Value = item.Department;
                    deptSheet.Cell(deptRow, 2).Value = item.Total;
                    deptSheet.Cell(deptRow, 3).Value = item.Waiting;
                    deptSheet.Cell(deptRow, 4).Value = item.Called;
                    deptSheet.Cell(deptRow, 5).Value = item.Scanning;
                    deptSheet.Cell(deptRow, 6).Value = item.Reporting;
                    deptSheet.Cell(deptRow, 7).Value = item.Completed;
                    deptSheet.Cell(deptRow, 8).Value = item.Skipped;
                    deptSheet.Cell(deptRow, 9).Value = item.Critical;
                    deptRow++;
                }

                deptSheet.Columns().AdjustToContents();

                // ============================================
                // MODALITY ANALYSIS SHEET
                // ============================================
                var modalitySheet = workbook.Worksheets.Add("Modality Analysis");
                modalitySheet.Cell(1, 1).Value = "Modality-wise Analysis";
                modalitySheet.Cell(1, 1).Style.Font.Bold = true;
                modalitySheet.Cell(1, 1).Style.Font.FontSize = 14;

                var modalityHeaders = new[] {
     "Modality Code",
     "Modality Name",
     "Total",
     "Waiting",
     "Scanning",
     "Reporting",
     "Completed",
     "Critical"
 };
                for (int i = 0; i < modalityHeaders.Length; i++)
                {
                    modalitySheet.Cell(3, i + 1).Value = modalityHeaders[i];
                    modalitySheet.Cell(3, i + 1).Style.Font.Bold = true;
                    modalitySheet.Cell(3, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                var modalityData = await _context.QueueTokens
                    .Where(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date)
                    .Include(x => x.Modality)
                    .Where(x => x.Modality != null)
                    .GroupBy(x => new { x.Modality.ModalityCode, x.Modality.ModalityName })
                    .Select(g => new
                    {
                        ModalityCode = g.Key.ModalityCode,
                        ModalityName = g.Key.ModalityName,
                        Total = g.Count(),
                        Waiting = g.Count(x => x.StatusId == 1),
                        Scanning = g.Count(x => x.StatusId == 3),
                        Reporting = g.Count(x => x.StatusId == 4),
                        Completed = g.Count(x => x.StatusId == 5),
                        Critical = g.Count(x => x.StatusId == 7)
                    })
                    .OrderByDescending(x => x.Total)
                    .ToListAsync();

                int modalityRow = 4;
                foreach (var item in modalityData)
                {
                    modalitySheet.Cell(modalityRow, 1).Value = item.ModalityCode;
                    modalitySheet.Cell(modalityRow, 2).Value = item.ModalityName;
                    modalitySheet.Cell(modalityRow, 3).Value = item.Total;
                    modalitySheet.Cell(modalityRow, 4).Value = item.Waiting;
                    modalitySheet.Cell(modalityRow, 5).Value = item.Scanning;
                    modalitySheet.Cell(modalityRow, 6).Value = item.Reporting;
                    modalitySheet.Cell(modalityRow, 7).Value = item.Completed;
                    modalitySheet.Cell(modalityRow, 8).Value = item.Critical;
                    modalityRow++;
                }

                modalitySheet.Columns().AdjustToContents();

                // ============================================
                // CRITICAL RESULTS SHEET
                // ============================================
                var criticalSheet = workbook.Worksheets.Add("Critical Results");
                criticalSheet.Cell(1, 1).Value = "Critical Results";
                criticalSheet.Cell(1, 1).Style.Font.Bold = true;
                criticalSheet.Cell(1, 1).Style.Font.FontSize = 14;

                var criticalHeaders = new[] {
     "Token",
     "Patient",
     "Department",
     "Modality",
     "Status",
     "Priority",
     "Issued Time"
 };
                for (int i = 0; i < criticalHeaders.Length; i++)
                {
                    criticalSheet.Cell(3, i + 1).Value = criticalHeaders[i];
                    criticalSheet.Cell(3, i + 1).Style.Font.Bold = true;
                    criticalSheet.Cell(3, i + 1).Style.Fill.BackgroundColor = XLColor.Red;
                    criticalSheet.Cell(3, i + 1).Style.Font.FontColor = XLColor.White;
                }

                var criticalData = queues
                    .Where(x => x.StatusId == 7 || x.PriorityType == "Emergency")
                    .ToList();

                int criticalRow = 4;
                foreach (var item in criticalData)
                {
                    criticalSheet.Cell(criticalRow, 1).Value = item.TokenNumber;
                    criticalSheet.Cell(criticalRow, 2).Value = item.Patient?.PatientName ?? "N/A";
                    criticalSheet.Cell(criticalRow, 3).Value = item.Department?.DepartmentName ?? "N/A";
                    criticalSheet.Cell(criticalRow, 4).Value = item.Modality != null ? $"{item.Modality.ModalityCode} - {item.Modality.ModalityName}" : "N/A";
                    criticalSheet.Cell(criticalRow, 5).Value = item.Status?.StatusName ?? "Unknown";
                    criticalSheet.Cell(criticalRow, 6).Value = item.PriorityType ?? "Normal";
                    criticalSheet.Cell(criticalRow, 7).Value = item.IssuedTime.ToString("dd-MM-yyyy HH:mm");

                    // Highlight critical rows - FIXED: Using LightRed (it exists in XLColor)
                    if (item.StatusId == 7)
                    {
                        criticalSheet.Row(criticalRow).Style.Fill.BackgroundColor = XLColor.Red;
                    }
                    criticalRow++;
                }

                criticalSheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"QueueReport_{from:yyyy-MM-dd}_to_{to:yyyy-MM-dd}.xlsx"
                    );
                }
            }
        }

        public async Task<IActionResult> ExportPdf(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var from = fromDate ?? DateTime.Today.AddDays(-30);
                var to = toDate ?? DateTime.Today;

                var queues = await _context.QueueTokens
                    .Include(x => x.Department)
                    .Include(x => x.Service)
                    .Include(x => x.Patient)
                    .Include(x => x.Status)
                    .Include(x => x.Modality)  // ADDED
                    .Include(x => x.Doctor)    // ADDED
                    .Where(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date)
                    .OrderByDescending(x => x.Id)
                    .Take(50)
                    .ToListAsync();

                using (var stream = new MemoryStream())
                {
                    // Create document
                    using (var document = new iTextSharp.text.Document(PageSize.A4.Rotate()))
                    {
                        var writer = PdfWriter.GetInstance(document, stream);
                        document.Open();

                        // Define colors using BaseColor constructor
                        var lightGray = new BaseColor(211, 211, 211);
                        var white = new BaseColor(255, 255, 255);
                        var darkBlue = new BaseColor(52, 73, 94);
                        var lightBlue = new BaseColor(240, 248, 255);
                        var veryLightGray = new BaseColor(248, 249, 250);

                        // Fonts
                        var titleFont = FontFactory.GetFont("Arial", 18, Font.BOLD);
                        var headingFont = FontFactory.GetFont("Arial", 14, Font.BOLD);
                        var subHeadingFont = FontFactory.GetFont("Arial", 12, Font.BOLD);
                        var cellFont = FontFactory.GetFont("Arial", 10, Font.NORMAL);
                        var headerFont = FontFactory.GetFont("Arial", 10, Font.BOLD);

                        // Logo/Title
                        var title = new Paragraph("Queue Management Report", titleFont);
                        title.Alignment = Element.ALIGN_CENTER;
                        document.Add(title);

                        // Subtitle
                        var subtitle = new Paragraph($"Period: {from:dd-MM-yyyy} to {to:dd-MM-yyyy}  |  Generated: {DateTime.Now:dd-MM-yyyy HH:mm}", headingFont);
                        subtitle.Alignment = Element.ALIGN_CENTER;
                        document.Add(subtitle);
                        document.Add(new Paragraph(" "));

                        // KPI Summary Table - UPDATED with all 7 statuses
                        var kpiTable = new PdfPTable(7);
                        kpiTable.WidthPercentage = 100;
                        kpiTable.SpacingBefore = 10f;
                        kpiTable.SpacingAfter = 20f;

                        // Headers - ALL 7 STATUSES
                        var headers = new[] { "Total", "Waiting", "Called", "Scanning", "Reporting", "Completed", "Skipped" };
                        foreach (var h in headers)
                        {
                            var cell = new PdfPCell(new Phrase(h, headerFont));
                            cell.BackgroundColor = lightGray;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            cell.Padding = 5;
                            kpiTable.AddCell(cell);
                        }

                        // Values - ALL 7 STATUSES
                        var total = queues.Count;
                        var waiting = queues.Count(x => x.StatusId == 1);
                        var called = queues.Count(x => x.StatusId == 2);
                        var scanning = queues.Count(x => x.StatusId == 3);     // UPDATED
                        var reporting = queues.Count(x => x.StatusId == 4);    // NEW
                        var completed = queues.Count(x => x.StatusId == 5);
                        var skipped = queues.Count(x => x.StatusId == 6);
                        // Critical not shown in summary table to keep it clean

                        var values = new[] { total, waiting, called, scanning, reporting, completed, skipped };
                        foreach (var v in values)
                        {
                            var cell = new PdfPCell(new Phrase(v.ToString(), cellFont));
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            cell.Padding = 5;
                            kpiTable.AddCell(cell);
                        }

                        document.Add(kpiTable);

                        // ============================================
                        // DATA TABLE - UPDATED with Modality column
                        // ============================================
                        var dataTable = new PdfPTable(8); // Increased to 8 columns
                        dataTable.WidthPercentage = 100;
                        dataTable.SetWidths(new float[] { 1f, 1.5f, 1.5f, 1.5f, 1.5f, 1.5f, 1.5f, 1.8f });
                        dataTable.SpacingBefore = 10f;

                        // Table Headers - 8 columns with Modality
                        var dataHeaders = new[] {
             "TOKEN #",
             "PATIENT",
             "DEPARTMENT",
             "MODALITY",    // NEW
             "STATUS",
             "PRIORITY",
             "ISSUED TIME",
             "COMPLETED"
         };
                        foreach (var h in dataHeaders)
                        {
                            var cell = new PdfPCell(new Phrase(h, headerFont));
                            cell.BackgroundColor = darkBlue;
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                            cell.Padding = 6;
                            cell.Phrase.Font.Color = white;
                            dataTable.AddCell(cell);
                        }

                        // Data Rows
                        int rowNum = 0;
                        foreach (var item in queues)
                        {
                            var statusName = item.Status?.StatusName ?? "Unknown";

                            // Status colors - UPDATED with all statuses
                            BaseColor statusColor;
                            switch (statusName)
                            {
                                case "Waiting":
                                    statusColor = new BaseColor(255, 243, 205);
                                    break;
                                case "Called":
                                    statusColor = new BaseColor(209, 236, 241);
                                    break;
                                case "Scanning":
                                    statusColor = new BaseColor(204, 229, 255);
                                    break;
                                case "Reporting":
                                    statusColor = new BaseColor(232, 212, 248);
                                    break;
                                case "Completed":
                                    statusColor = new BaseColor(212, 237, 218);
                                    break;
                                case "Skipped":
                                    statusColor = new BaseColor(248, 215, 218);
                                    break;
                                case "Critical":
                                    statusColor = new BaseColor(248, 215, 218);
                                    break;
                                default:
                                    statusColor = white;
                                    break;
                            }

                            // Alternate row colors
                            var rowColor = rowNum % 2 == 0 ? white : veryLightGray;

                            // Modality display
                            var modalityDisplay = item.Modality != null ? $"{item.Modality.ModalityCode} - {item.Modality.ModalityName}" : "N/A";

                            var cells = new[]
                            {
                 item.TokenNumber,
                 item.Patient?.PatientName ?? "N/A",
                 item.Department?.DepartmentName ?? "N/A",
                 modalityDisplay,  // NEW
                 statusName,
                 item.PriorityType ?? "Normal",
                 item.IssuedTime.ToString("dd-MM-yyyy HH:mm"),
                 item.CompletedTime?.ToString("dd-MM-yyyy HH:mm") ?? "N/A"
             };

                            foreach (var cellText in cells)
                            {
                                var cell = new PdfPCell(new Phrase(cellText, cellFont));
                                cell.BackgroundColor = rowColor;
                                cell.Padding = 5;
                                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                cell.VerticalAlignment = Element.ALIGN_MIDDLE;

                                // Highlight status cell
                                if (cellText == statusName)
                                {
                                    cell.BackgroundColor = statusColor;
                                }

                                // Highlight Critical rows
                                if (statusName == "Critical")
                                {
                                    cell.BackgroundColor = new BaseColor(248, 215, 218);
                                }

                                dataTable.AddCell(cell);
                            }

                            rowNum++;
                        }

                        document.Add(dataTable);

                        // ============================================
                        // CRITICAL RESULTS SECTION
                        // ============================================
                        var criticalData = queues.Where(x => x.StatusId == 7 || x.PriorityType == "Emergency").ToList();
                        if (criticalData.Any())
                        {
                            document.Add(new Paragraph(" "));
                            var criticalTitle = new Paragraph("Critical Results", subHeadingFont);
                            criticalTitle.Alignment = Element.ALIGN_LEFT;
                            document.Add(criticalTitle);

                            var criticalTable = new PdfPTable(6);
                            criticalTable.WidthPercentage = 100;
                            criticalTable.SetWidths(new float[] { 1f, 1.5f, 1.5f, 1.5f, 1.5f, 1.8f });
                            criticalTable.SpacingBefore = 5f;

                            var criticalHeaders = new[] {
                 "TOKEN #",
                 "PATIENT",
                 "DEPARTMENT",
                 "MODALITY",    // NEW
                 "STATUS",
                 "ISSUED TIME"
             };

                            foreach (var h in criticalHeaders)
                            {
                                var cell = new PdfPCell(new Phrase(h, headerFont));
                                cell.BackgroundColor = new BaseColor(220, 53, 69);
                                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cell.Padding = 5;
                                cell.Phrase.Font.Color = white;
                                criticalTable.AddCell(cell);
                            }

                            foreach (var item in criticalData)
                            {
                                var modalityDisplay = item.Modality != null ? $"{item.Modality.ModalityCode} - {item.Modality.ModalityName}" : "N/A";
                                var cells = new[]
                                {
                     item.TokenNumber,
                     item.Patient?.PatientName ?? "N/A",
                     item.Department?.DepartmentName ?? "N/A",
                     modalityDisplay,
                     item.Status?.StatusName ?? "Unknown",
                     item.IssuedTime.ToString("dd-MM-yyyy HH:mm")
                 };

                                foreach (var cellText in cells)
                                {
                                    var cell = new PdfPCell(new Phrase(cellText, cellFont));
                                    cell.BackgroundColor = new BaseColor(255, 240, 240);
                                    cell.Padding = 4;
                                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                                    criticalTable.AddCell(cell);
                                }
                            }

                            document.Add(criticalTable);
                        }

                        // ============================================
                        // DEPARTMENT SUMMARY TABLE
                        // ============================================
                        var deptSummary = queues
                            .Where(x => x.Department != null)
                            .GroupBy(x => x.Department.DepartmentName)
                            .Select(g => new
                            {
                                Department = g.Key,
                                Total = g.Count(),
                                Waiting = g.Count(x => x.StatusId == 1),
                                Called = g.Count(x => x.StatusId == 2),
                                Scanning = g.Count(x => x.StatusId == 3),
                                Reporting = g.Count(x => x.StatusId == 4),
                                Completed = g.Count(x => x.StatusId == 5),
                                Skipped = g.Count(x => x.StatusId == 6),
                                Critical = g.Count(x => x.StatusId == 7)
                            })
                            .OrderByDescending(x => x.Total)
                            .ToList();

                        if (deptSummary.Any())
                        {
                            document.Add(new Paragraph(" "));
                            var deptTitle = new Paragraph("Department-wise Summary", subHeadingFont);
                            deptTitle.Alignment = Element.ALIGN_LEFT;
                            document.Add(deptTitle);

                            var deptTable = new PdfPTable(9);
                            deptTable.WidthPercentage = 100;
                            deptTable.SetWidths(new float[] { 1.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f });
                            deptTable.SpacingBefore = 5f;

                            var deptHeaders = new[] {
                 "Department", "Total", "Wait", "Called", "Scan", "Report", "Comp", "Skip", "Crit"
             };

                            foreach (var h in deptHeaders)
                            {
                                var cell = new PdfPCell(new Phrase(h, headerFont));
                                cell.BackgroundColor = lightGray;
                                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                                cell.Padding = 4;
                                deptTable.AddCell(cell);
                            }

                            foreach (var item in deptSummary)
                            {
                                var cells = new[]
                                {
                     item.Department,
                     item.Total.ToString(),
                     item.Waiting.ToString(),
                     item.Called.ToString(),
                     item.Scanning.ToString(),
                     item.Reporting.ToString(),
                     item.Completed.ToString(),
                     item.Skipped.ToString(),
                     item.Critical.ToString()
                 };

                                foreach (var cellText in cells)
                                {
                                    var cell = new PdfPCell(new Phrase(cellText, cellFont));
                                    cell.Padding = 4;
                                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cell.VerticalAlignment = Element.ALIGN_MIDDLE;

                                    // Highlight Critical column
                                    if (cellText == item.Critical.ToString() && item.Critical > 0)
                                    {
                                        cell.BackgroundColor = new BaseColor(248, 215, 218);
                                    }

                                    deptTable.AddCell(cell);
                                }
                            }

                            document.Add(deptTable);
                        }

                        // Footer
                        var footer = new Paragraph($"Generated on {DateTime.Now:dd-MM-yyyy HH:mm} | Page {document.PageNumber} | Total Records: {queues.Count}", cellFont);
                        footer.Alignment = Element.ALIGN_CENTER;
                        footer.SpacingBefore = 20f;
                        document.Add(footer);

                        document.Close();
                        writer.Close();
                    }

                    return File(
                        stream.ToArray(),
                        "application/pdf",
                        $"QueueReport_{from:yyyy-MM-dd}_to_{to:yyyy-MM-dd}.pdf"
                    );
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating PDF");
                return StatusCode(500, "Error generating PDF: " + ex.Message);
            }
        }

        public async Task<IActionResult> ExportPowerPoint(DateTime? fromDate, DateTime? toDate)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-30);
            var to = toDate ?? DateTime.Today;

            var queues = await _context.QueueTokens
                .Include(x => x.Department)
                .Include(x => x.Patient)
                .Include(x => x.Status)
                .Where(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date)
                .ToListAsync();

            var total = queues.Count;
            var waiting = queues.Count(x => x.StatusId == 1);
            var called = queues.Count(x => x.StatusId == 2);
            var completed = queues.Count(x => x.StatusId == 4);
            var skipped = queues.Count(x => x.StatusId == 5);

            // Create a simple PowerPoint using Open XML
            // For this example, we'll return a simple HTML file that can be opened in PowerPoint
            var htmlContent = $@"
 <html>
 <head>
     <meta charset='UTF-8'>
     <title>Queue Management Report</title>
     <style>
         body {{ font-family: Arial, sans-serif; padding: 40px; }}
         h1 {{ color: #1a2332; border-bottom: 3px solid #0d6efd; padding-bottom: 10px; }}
         .kpi-container {{ display: flex; gap: 20px; margin: 30px 0; flex-wrap: wrap; }}
         .kpi-box {{ background: #f8f9fa; padding: 20px; border-radius: 10px; min-width: 120px; text-align: center; border-left: 4px solid #0d6efd; }}
         .kpi-box .number {{ font-size: 28px; font-weight: bold; }}
         .kpi-box .label {{ color: #6c757d; font-size: 14px; }}
         table {{ width: 100%; border-collapse: collapse; margin-top: 20px; }}
         th {{ background: #0d6efd; color: white; padding: 10px; text-align: left; }}
         td {{ padding: 10px; border-bottom: 1px solid #dee2e6; }}
         .footer {{ margin-top: 40px; color: #6c757d; font-size: 12px; text-align: center; }}
     </style>
 </head>
 <body>
     <h1>📊 Queue Management Report</h1>
     <p><strong>Period:</strong> {from:dd-MM-yyyy} to {to:dd-MM-yyyy}</p>
     <p><strong>Generated:</strong> {DateTime.Now:dd-MM-yyyy HH:mm}</p>

     <div class='kpi-container'>
         <div class='kpi-box'><div class='number'>{total}</div><div class='label'>Total Tokens</div></div>
         <div class='kpi-box' style='border-left-color: #ffc107;'><div class='number'>{waiting}</div><div class='label'>Waiting</div></div>
         <div class='kpi-box' style='border-left-color: #0dcaf0;'><div class='number'>{called}</div><div class='label'>Called</div></div>
         <div class='kpi-box' style='border-left-color: #28a745;'><div class='number'>{completed}</div><div class='label'>Completed</div></div>
         <div class='kpi-box' style='border-left-color: #dc3545;'><div class='number'>{skipped}</div><div class='label'>Skipped</div></div>
     </div>

     <h2>Department-wise Distribution</h2>
     <table>
         <thead><tr><th>Department</th><th>Total</th><th>Waiting</th><th>Completed</th></tr></thead>
         <tbody>
             {string.Join("", await GetDepartmentRowsAsync(from, to))}
         </tbody>
     </table>

     <div class='footer'>
         <p>Generated by Queue Management System | All Rights Reserved</p>
     </div>
 </body>
 </html>";

            var bytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                $"QueueReport_{from:yyyy-MM-dd}_to_{to:yyyy-MM-dd}.pptx"
            );
        }

        private async Task<List<string>> GetDepartmentRowsAsync(DateTime from, DateTime to)
        {
            var deptData = await _context.QueueTokens
                .Where(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date)
                .Include(x => x.Department)
                .Where(x => x.Department != null)
                .GroupBy(x => x.Department.DepartmentName)
                .Select(g => new
                {
                    Department = g.Key,
                    Total = g.Count(),
                    Waiting = g.Count(x => x.StatusId == 1),
                    Completed = g.Count(x => x.StatusId == 4)
                })
                .OrderByDescending(x => x.Total)
                .Take(10)
                .ToListAsync();

            return deptData.Select(d =>
                $"<tr><td>{d.Department}</td><td>{d.Total}</td><td>{d.Waiting}</td><td>{d.Completed}</td></tr>"
            ).ToList();
        }

        // ============================================
        // GET BOTTLENECKS API (Requirement #12)
        // ============================================
        [HttpGet]
        public async Task<IActionResult> GetBottlenecks(DateTime? fromDate, DateTime? toDate)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-30);
            var to = toDate ?? DateTime.Today;

            var bottlenecks = await _context.QueueTokens
                .Where(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date)
                .Where(x => x.StatusId == 1)
                .Include(x => x.Department)
                .GroupBy(x => x.DepartmentId)
                .Select(g => new
                {
                    DepartmentId = g.Key,
                    DepartmentName = g.FirstOrDefault().Department.DepartmentName,
                    WaitingCount = g.Count(),
                    AvgWaitTime = g.Average(x => (double?)EF.Functions.DateDiffMinute(x.IssuedTime, DateTime.Now)) ?? 0,
                    CriticalCount = g.Count(x => x.PriorityType == "Emergency")
                })
                .Where(x => x.WaitingCount > 5)
                .OrderByDescending(x => x.WaitingCount)
                .ToListAsync();

            return Json(bottlenecks);
        }

        // ============================================
        // GET CRITICAL RESULTS API (Requirement #9)
        // ============================================
        [HttpGet]
        public async Task<IActionResult> GetCriticalResults()
        {
            var critical = await _context.QueueTokens
                .Where(x => x.PriorityType == "Emergency" && x.StatusId == 1)
                .Include(x => x.Patient)
                .Include(x => x.Department)
                .OrderByDescending(x => x.PriorityLevel)
                .ThenBy(x => x.IssuedTime)
                .Take(10)
                .Select(x => new
                {
                    x.Id,
                    x.TokenNumber,
                    PatientName = x.Patient.PatientName,
                    DepartmentName = x.Department.DepartmentName,
                    x.IssuedTime,
                    WaitTime = (int)(DateTime.Now - x.IssuedTime).TotalMinutes
                })
                .ToListAsync();

            return Json(critical);
        }

        // ============================================
        // GET TURNAROUND TIME API (Requirement #10)
        // ============================================     
        [HttpGet]
        public async Task<IActionResult> GetTurnaroundTime(int months = 6)
        {
            try
            {
                // Fetch ALL completed tokens
                var tokens = await _context.QueueTokens
                    .Where(x => x.CompletedTime.HasValue)
                    .Select(x => new { x.IssuedTime, x.CompletedTime })
                    .ToListAsync();

                // Calculate for ALL months - FILTER OUT negative TAT values
                var allMonthsData = tokens
                    .Where(x => x.CompletedTime.Value > x.IssuedTime) // Only include valid TAT (positive)
                    .GroupBy(x => new { x.IssuedTime.Year, x.IssuedTime.Month })
                    .Select(g => new
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        MonthLabel = $"{g.Key.Year}-{g.Key.Month:D2}",
                        ActualTAT = Math.Round(g.Average(x => (x.CompletedTime.Value - x.IssuedTime).TotalMinutes), 1),
                        TargetTAT = 120,
                        StudiesCompleted = g.Count()
                    })
                    .OrderBy(x => x.Year)
                    .ThenBy(x => x.Month)
                    .ToList();

                // Check if we have data
                if (!allMonthsData.Any())
                {
                    // Return empty array if no valid data
                    return Json(new List<object>());
                }

                // Get date range
                var firstMonth = allMonthsData.First();
                var lastMonth = allMonthsData.Last();

                // Generate all months between first and last
                var allMonths = new List<string>();
                var current = new DateTime(firstMonth.Year, firstMonth.Month, 1);
                var end = new DateTime(lastMonth.Year, lastMonth.Month, 1);

                while (current <= end)
                {
                    allMonths.Add($"{current.Year}-{current.Month:D2}");
                    current = current.AddMonths(1);
                }

                // Merge data with all months (fill in missing months)
                var result = allMonths
                    .Select(m => new
                    {
                        Month = m,
                        ActualTAT = allMonthsData.FirstOrDefault(d => d.MonthLabel == m)?.ActualTAT ?? 0,
                        TargetTAT = 120,
                        StudiesCompleted = allMonthsData.FirstOrDefault(d => d.MonthLabel == m)?.StudiesCompleted ?? 0
                    })
                    .OrderBy(x => x.Month)
                    .ToList();

                // Return only last 'months' months
                var finalResult = result
                    .Skip(Math.Max(0, result.Count - months))
                    .ToList();

                return Json(finalResult);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetTurnaroundTime: {ex.Message}");
                return Json(new List<object>());
            }
        }

        // ============================================
        // GET QUEUE STATISTICS API (Requirement #14)
        // ============================================
        [HttpGet]
        public async Task<IActionResult> GetQueueStatistics(DateTime? fromDate, DateTime? toDate)
        {
            var from = fromDate ?? DateTime.Today.AddDays(-30);
            var to = toDate ?? DateTime.Today;

            var stats = new
            {
                Total = await _context.QueueTokens.CountAsync(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date),
                Waiting = await _context.QueueTokens.CountAsync(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date && x.StatusId == 1),
                Called = await _context.QueueTokens.CountAsync(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date && x.StatusId == 2),
                Serving = await _context.QueueTokens.CountAsync(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date && x.StatusId == 3),
                Completed = await _context.QueueTokens.CountAsync(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date && x.StatusId == 4),
                Skipped = await _context.QueueTokens.CountAsync(x => x.CreatedDate.Date >= from.Date && x.CreatedDate.Date <= to.Date && x.StatusId == 5)
            };

            return Json(stats);
        }

        [HttpGet]
        public async Task<IActionResult> GetTokenDetail(string tokenNumber)
        {
            var token = await _context.QueueTokens
                .Include(x => x.Patient)
                .Include(x => x.Department)
                .Include(x => x.Service)
                .Include(x => x.Status)
                .Include(x => x.Doctor)
                .Include(x => x.Modality)
                .FirstOrDefaultAsync(x => x.TokenNumber == tokenNumber);

            if (token == null)
            {
                return Json(new { success = false, message = "Token not found" });
            }

            // Calculate time metrics
            string waitTimeDisplay = "N/A";
            int waitTimeMinutes = 0;
            if (token.CalledTime.HasValue)
            {
                waitTimeMinutes = (int)(token.CalledTime.Value - token.IssuedTime).TotalMinutes;
                waitTimeDisplay = FormatTime(waitTimeMinutes);
            }

            int scanDuration = 0;
            if (token.ScanStartTime.HasValue && token.ReportingStartTime.HasValue)
            {
                scanDuration = (int)(token.ReportingStartTime.Value - token.ScanStartTime.Value).TotalMinutes;
            }

            int reportingDuration = 0;
            if (token.ReportingStartTime.HasValue && token.ReportCompletedTime.HasValue)
            {
                reportingDuration = (int)(token.ReportCompletedTime.Value - token.ReportingStartTime.Value).TotalMinutes;
            }

            int serviceDuration = 0;
            if (token.ServiceStartTime.HasValue && token.CompletedTime.HasValue)
            {
                serviceDuration = (int)(token.CompletedTime.Value - token.ServiceStartTime.Value).TotalMinutes;
            }

            string turnaroundDisplay = "N/A";
            int totalTurnaroundTime = 0;
            if (token.CompletedTime.HasValue)
            {
                totalTurnaroundTime = (int)(token.CompletedTime.Value - token.IssuedTime).TotalMinutes;
                turnaroundDisplay = FormatTime(totalTurnaroundTime);
            }

            return Json(new
            {
                success = true,

                // Basic Information
                tokenNumber = token.TokenNumber,
                tokenId = token.Id,
                queueDate = token.QueueDate.ToString("dd MMM yyyy"),
                queueType = token.QueueType ?? "Regular",

                // Status Information
                statusId = token.StatusId,
                statusName = token.Status?.StatusName ?? "Unknown",
                isCritical = token.StatusId == 7,
                isCompleted = token.StatusId == 5,
                isWaiting = token.StatusId == 1,
                isCalled = token.StatusId == 2,
                isScanning = token.StatusId == 3,
                isReporting = token.StatusId == 4,
                isSkipped = token.StatusId == 6,

                // Patient Information
                patientId = token.PatientId,
                patientName = token.Patient?.PatientName ?? "N/A",
                patientPhone = token.Patient?.MobileNumber ?? token.MobileNumber ?? "N/A",

                // Department & Service
                departmentId = token.DepartmentId,
                departmentName = token.Department?.DepartmentName ?? "N/A",
                serviceId = token.ServiceId,
                serviceName = token.Service?.ServiceName ?? "N/A",

                // Doctor Information
                doctorId = token.DoctorId,
                doctorName = token.Doctor?.FullName ?? token.Doctor?.FullName ?? "N/A",

                // Modality Information
                modalityId = token.ModalityId,
                modalityName = token.Modality?.ModalityName ?? "N/A",
                modalityCode = token.Modality?.ModalityCode ?? "N/A",

                // Counter Information
                counterId = token.CounterId,
                counterName = token.Counter?.CounterName ?? "N/A",

                // Priority Information
                priorityType = token.PriorityType ?? "Normal",
                priorityLevel = token.PriorityLevel,
                priorityOrder = token.PriorityOrder,

                // Contact Information - From your table
                mobileNumber = token.MobileNumber ?? "N/A",
                customerName = token.CustomerName ?? "N/A",

                // Timeline - All dates from your table
                issuedTime = token.IssuedTime.ToString("dd MMM yyyy HH:mm"),
                issuedDate = token.IssuedTime.ToString("yyyy-MM-dd"),
                calledTime = token.CalledTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                scanStartTime = token.ScanStartTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                serviceStartTime = token.ServiceStartTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                reportingStartTime = token.ReportingStartTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                reportCompletedTime = token.ReportCompletedTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                completedTime = token.CompletedTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                criticalMarkedTime = token.CriticalMarkedTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                missedDateTime = token.MissedDateTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",

                // Time Metrics - Calculated from the dates
                waitTimeDisplay = waitTimeDisplay,
                waitTimeMinutes = waitTimeMinutes,
                scanDuration = scanDuration,
                reportingDuration = reportingDuration,
                serviceDuration = serviceDuration,
                turnaroundDisplay = turnaroundDisplay,
                totalTurnaroundTime = totalTurnaroundTime,
                estimatedWaitMinutes = token.EstimatedWaitMinutes ?? 0,

                // Queue Position (calculated if needed)
                queuePosition = 0,
                totalWaitingAhead = 0,

                // Additional Information
                remarks = token.Remarks ?? "N/A",
                createdBy = token.CreatedBy,
                createdDate = token.CreatedDate.ToString("dd MMM yyyy HH:mm"),
                updatedBy = token.UpdatedBy,
                updatedDate = token.UpdatedDate?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                usedBy = token.UsedBy
            });
        }

        private string FormatTime(int minutes)
        {
            if (minutes <= 0)
                return "N/A";

            if (minutes < 60)
                return $"{minutes} min";

            var hours = minutes / 60;
            var remainingMinutes = minutes % 60;

            if (remainingMinutes == 0)
                return $"{hours}h";

            return $"{hours}h {remainingMinutes}m";
        }

        [HttpGet]
        public async Task<IActionResult> GetTokensByStatus(string statusType, int count, string departmentName = null)
        {
            try
            {
                // Status mapping based on your Status table
                var statusMapping = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
 {
     { "waiting", 1 },
     { "called", 2 },
     { "scanning", 3 },
     { "reporting", 4 },
     { "completed", 5 },
     { "skipped", 6 },
     { "critical", 7 }
 };

                IQueryable<QueueToken> query = _context.QueueTokens
                    .Include(x => x.Patient)
                    .Include(x => x.Department)
                    .Include(x => x.Service)
                    .Include(x => x.Status)
                    .Include(x => x.Doctor)
                    .Include(x => x.Modality);

                // Apply status filter
                if (!string.IsNullOrEmpty(statusType) &&
                    statusType.ToLower() != "total" &&
                    statusType.ToLower() != "department")
                {
                    if (statusMapping.TryGetValue(statusType.ToLower(), out int statusId))
                    {
                        query = query.Where(x => x.StatusId == statusId);
                    }
                    else
                    {
                        return Json(new
                        {
                            success = true,
                            data = new List<object>(),
                            count = 0,
                            statusType = statusType,
                            departmentName = departmentName,
                            message = "Invalid status type"
                        });
                    }
                }

                // Apply department filter if provided
                if (!string.IsNullOrEmpty(departmentName))
                {
                    query = query.Where(x => x.Department.DepartmentName == departmentName);
                }

                // Get dates from ViewBag
                string fromDateStr = ViewBag.FromDate?.ToString();
                string toDateStr = ViewBag.ToDate?.ToString();

                DateTime? fromDate = null;
                DateTime? toDate = null;

                if (!string.IsNullOrEmpty(fromDateStr))
                {
                    fromDate = DateTime.Parse(fromDateStr);
                }

                if (!string.IsNullOrEmpty(toDateStr))
                {
                    toDate = DateTime.Parse(toDateStr).AddDays(1);
                }

                // Apply date range filter
                if (fromDate.HasValue && toDate.HasValue)
                {
                    var from = fromDate.Value;
                    var to = toDate.Value;
                    query = query.Where(x => x.IssuedTime >= from && x.IssuedTime < to);
                }

                // Order by priority and issued time
                query = query.OrderByDescending(x => x.PriorityType == "Emergency")
                             .ThenByDescending(x => x.PriorityType == "VIP")
                             .ThenByDescending(x => x.IssuedTime);

                // Limit results
                int takeCount = count > 0 && count <= 100 ? count : (count > 100 ? 100 : 20);
                query = query.Take(takeCount);

                var tokens = await query.ToListAsync();

                var result = tokens.Select(token => new
                {
                    tokenNumber = token.TokenNumber,
                    queueDate = token.QueueDate.ToString("dd MMM yyyy"),
                    patientName = token.Patient?.PatientName ?? "N/A",
                    departmentName = token.Department?.DepartmentName ?? "N/A",
                    serviceName = token.Service?.ServiceName ?? "N/A",
                    modalityName = token.Modality?.ModalityName ?? "N/A",
                    modalityCode = token.Modality?.ModalityCode ?? "N/A",
                    doctorName = token.Doctor?.FullName ?? "N/A",
                    statusName = token.Status?.StatusName ?? "Unknown",
                    statusId = token.StatusId,
                    issuedTime = token.IssuedTime.ToString("dd MMM yyyy HH:mm"),
                    priorityType = token.PriorityType ?? "Normal",
                    priorityLevel = token.PriorityLevel,
                    mobileNumber = token.MobileNumber ?? "N/A",
                    customerName = token.CustomerName ?? "N/A",
                    waitTimeMinutes = token.EstimatedWaitMinutes ?? 0,
                    calledTime = token.CalledTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                    scanStartTime = token.ScanStartTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                    reportingStartTime = token.ReportingStartTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                    completedTime = token.CompletedTime?.ToString("dd MMM yyyy HH:mm") ?? "N/A",
                    isCritical = token.StatusId == 7,
                    hasModality = token.ModalityId.HasValue
                });

                return Json(new
                {
                    success = true,
                    data = result,
                    count = result.Count(),
                    statusType = statusType,
                    departmentName = departmentName,
                    totalAvailable = await query.CountAsync()
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error fetching tokens: " + ex.Message,
                    data = new List<object>()
                });
            }
        }

    }
}
