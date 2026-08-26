using ATTSystems.QMS.Data;
using ATTSystems.QMS.Models;
using ATTSystems.QMS.ViewModels;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Security.Claims;
using static ATTSystems.QMS.ViewModels.DashboardViewModel;

namespace ATTSystems.QMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }
        //        public async Task<IActionResult> GetDashboardData()
        //        {
        //            try
        //            {
        //                var today = DateOnly.FromDateTime(DateTime.Today);
        //                var queuetokens = new List<QueueToken>();
        //                int deptId = Convert.ToInt32(User.FindFirst("DeptId")?.Value);
        //                int roleid = Convert.ToInt32(User.FindFirst("RoleId")?.Value);
        //                if (roleid == 1)
        //                {
        //                    queuetokens = await _context.QueueTokens.Include(x => x.Status).Where(x => x.QueueDate == today).ToListAsync();
        //                }
        //                else
        //                {
        //                    queuetokens = await _context.QueueTokens.Include(x => x.Status).Where(x => x.QueueDate == today && x.DepartmentId == deptId).ToListAsync();
        //                }
        //                var now = DateTime.Now;
        //                var todayStart = now.Date;
        //                var todayEnd = todayStart.AddDays(1);
        //                var viewModel = new DashboardViewModel();

        //                // ============================================================
        //                // 1. GET SUMMARY COUNTS
        //                // ============================================================
        //                var totalTokens = queuetokens.Count();
        //                var waitingTokens = queuetokens.Count(t => t.StatusId == 1);
        //                var calledTokens = queuetokens.Count(t => t.StatusId == 2);
        //                var servingTokens = queuetokens.Count(t => t.StatusId == 3);
        //                var completedTokens = queuetokens.Count(t => t.StatusId == 4);
        //                var skippedTokens = queuetokens.Count(t => t.StatusId == 5);
        //                var cancelledTokens = queuetokens.Count(t => t.StatusId == 6);
        //                // FIXED: Use DateTime comparison instead of DateOnly
        //                var todayNewTokens = queuetokens.Count(t => t.QueueDate == today);
        //                var activeCounters = await _context.Counters.CountAsync(c => c.IsActive);
        //                // ============================================================
        //                // 2. GET PERFORMANCE METRICS
        //                // ============================================================
        //                // FIXED: Use EstimatedWaitMinutes for avg wait time
        //                var avgWaitTime = queuetokens.Where(t => t.StatusId == 4).Average(t => (double?)t.EstimatedWaitMinutes) ?? 0;
        //                // FIXED: Calculate average service time from ServiceStartTime and CompletedTime
        //                double avgServiceTime = Math.Round(
        //    queuetokens
        //        .Where(t => t.StatusId == 4 &&
        //                    t.CalledTime.HasValue &&
        //                    t.CompletedTime.HasValue)
        //        .Select(t => (t.CompletedTime.Value - t.CalledTime.Value).TotalMinutes)
        //        .DefaultIfEmpty(0)
        //        .Average(),
        //    1
        //);
        //                var longestWaiting = queuetokens.Where(t => t.StatusId == 1 || t.StatusId == 2).OrderByDescending(t => t.EstimatedWaitMinutes).Select(t => new { t.TokenNumber, t.EstimatedWaitMinutes }).FirstOrDefault();
        //                // SLA Compliance (wait time <= 10 minutes)
        //                var slaCompliant = queuetokens.Count(t => t.StatusId == 4 && t.EstimatedWaitMinutes <= 10);

        //                var totalCompleted = queuetokens.Count(t => t.StatusId == 4);
        //                var slaCompliancePct = totalCompleted > 0 ? Math.Round((double)slaCompliant / totalCompleted * 100, 1) : 0;
        //                // ============================================================
        //                // 3. CALCULATE PERCENTAGES
        //                // ============================================================
        //                var waitingPct = totalTokens > 0 ? Math.Round((double)waitingTokens / totalTokens * 100, 1) : 0;
        //                var calledPct = totalTokens > 0 ? Math.Round((double)calledTokens / totalTokens * 100, 1) : 0;
        //                var servingPct = totalTokens > 0 ? Math.Round((double)servingTokens / totalTokens * 100, 1) : 0;
        //                var completedPct = totalTokens > 0 ? Math.Round((double)completedTokens / totalTokens * 100, 1) : 0;
        //                var skippedPct = totalTokens > 0 ? Math.Round((double)skippedTokens / totalTokens * 100, 1) : 0;
        //                var cancelledPct = totalTokens > 0 ? Math.Round((double)cancelledTokens / totalTokens * 100, 1) : 0;// ============================================================
        //                                                                                                                    // 4. GET LIVE QUEUE
        //                                                                                                                    // ============================================================
        //                var liveTokens = queuetokens.Where(t => t.StatusId == 1 || t.StatusId == 2 || t.StatusId == 3).OrderBy(t => t.QueueDate).Take(20)
        //                    .Select(t => new DashboardViewModel.LiveTokens
        //                    {
        //                        Id = Convert.ToInt32(t.Id),
        //                        TokenNumber = t.TokenNumber,
        //                        Name = t.CustomerName,
        //                        CounterId = t.CounterId,
        //                        CounterName = t.Counter != null ? t.Counter.CounterName : "Unassigned",
        //                        ServiceId = t.ServiceId,
        //                        Servicename = t.Service != null ? t.Service.ServiceName : "General",
        //                        StatusId = t.StatusId,
        //                        StatusName = t.Status.StatusName,
        //                        StatusClass = t.Status.StatusName,
        //                        WaitTimeMinutes = t.EstimatedWaitMinutes,
        //                        WaitTimeDisplay = t.EstimatedWaitMinutes.HasValue ? $"{t.EstimatedWaitMinutes} min" : "—",
        //                        QueueDate = t.QueueDate,
        //                        QueueDateDisplay = t.QueueDate.ToString("dd-MM-yy"),
        //                        Priority = t.PriorityLevel,
        //                        CustomerName = t.CustomerName
        //                    })
        //                    .ToList();
        //                // ============================================================
        //                // 5. GET COUNTER PERFORMANCE
        //                // ============================================================
        //                var counterPerformance = await _context.Counters
        //                    .Include(c => c.QueueTokens)
        //                    .Select(c => new DashboardViewModel.CounterPerformanceItem
        //                    {
        //                        CounterName = c.CounterName,
        //                        ServiceType = c.CounterName,
        //                        TokensServed = c.QueueTokens.Count(t => t.StatusId == 4),
        //                        PercentageOfTotal = 0
        //                    })
        //                    .ToListAsync();
        //                var totalServed = counterPerformance.Sum(c => c.TokensServed);
        //                foreach (var counter in counterPerformance)
        //                {
        //                    counter.PercentageOfTotal = totalServed > 0 ? Math.Round((double)counter.TokensServed / totalServed * 100, 1) : 0;
        //                    counter.Trend = GetTrend(counter.TokensServed);
        //                }
        //                // ============================================================
        //                // 6. GET RECENT ALERTS
        //                // ============================================================
        //                var recentAlerts = await GetRecentAlertsAsync();
        //                // ============================================================
        //                // 7. GET CHART DATA
        //                // ============================================================
        //                var chartData = await GetCounterChartDataAsync(todayStart, todayEnd);
        //                // ============================================================
        //                // 8. BUILD VIEW MODEL
        //                // ============================================================
        //                viewModel.TotalTokenIssued = totalTokens;
        //                viewModel.TotalTokenWaiting = waitingTokens;
        //                viewModel.TotalTokenInService = servingTokens;
        //                viewModel.TotalTokenCompleted = completedTokens;
        //                viewModel.TotalTokenCalled = calledTokens;
        //                viewModel.TotalTokenSkipped = skippedTokens;
        //                viewModel.TotalTokenCancelled = cancelledTokens;
        //                // Optional if you keep these properties
        //                viewModel.TotalTokenServed = completedTokens;
        //                viewModel.TotalTokenAbandoned = cancelledTokens;
        //                viewModel.TotalTokenEscalated = skippedTokens;
        //                viewModel.TodayNewTokens = todayNewTokens;
        //                viewModel.ActiveCounters = activeCounters;
        //                viewModel.AverageWaitTimeMinutes = Math.Round(avgWaitTime, 1);
        //                viewModel.AverageServiceTimeMinutes = avgServiceTime;
        //                viewModel.SLACompliancePercentage = slaCompliancePct;
        //                viewModel.SLATargetPercentage = 95;
        //                viewModel.SLAOnTarget = slaCompliancePct >= 95;
        //                viewModel.LongestWaitingMinutes = longestWaiting?.EstimatedWaitMinutes ?? 0;
        //                viewModel.LongestWaitingTokenId = longestWaiting?.TokenNumber ?? "N/A";
        //                // FIXED: Use the correct property name (LiveTokens, not LiveToken)
        //                viewModel.LiveToken = liveTokens;
        //                viewModel.CounterPerformance = counterPerformance;
        //                viewModel.RecentAlerts = recentAlerts;
        //                viewModel.CounterChartData = chartData;
        //                // ============================================================
        //                // 9. BUILD TOKEN DISTRIBUTION
        //                // ============================================================
        //                viewModel.TokenDistribution = new List<DashboardViewModel.TokenDistributionItem>
        //                 {
        //                        new DashboardViewModel.TokenDistributionItem
        //                        {
        //                            Status = "Waiting",
        //                            StatusClass = "waiting",
        //                            ColorHex = "#3182ce",
        //                            Count = waitingTokens,
        //                            Percentage = waitingPct
        //                        },
        //                        new DashboardViewModel.TokenDistributionItem
        //                        {
        //                            Status = "In Service",
        //                            StatusClass = "service",
        //                            ColorHex = "#ed8936",
        //                            Count = servingTokens,
        //                            Percentage = servingPct
        //                        },
        //                        new DashboardViewModel.TokenDistributionItem
        //                        {
        //                            Status = "Completed",
        //                            StatusClass = "completed",
        //                            ColorHex = "#38a169",
        //                            Count = completedTokens,
        //                            Percentage = completedPct
        //                        },
        //                        new DashboardViewModel.TokenDistributionItem
        //                        {
        //                           Status = "Cancelled",
        //                            Count = cancelledTokens,
        //                            Percentage = cancelledPct
        //                        }
        //                    };

        //                // ============================================================
        //                // 10. BUILD TOKEN TREND
        //                // ============================================================
        //                viewModel.TokenTrend = new List<DashboardViewModel.TokenTrendItem>
        //                {
        //            new DashboardViewModel.TokenTrendItem
        //            {
        //                Status = "Waiting",
        //                ColorHex = "#3182ce",
        //                Count = waitingTokens,
        //                Percentage = waitingPct
        //            },
        //            new DashboardViewModel.TokenTrendItem
        //            {
        //                Status = "In Service",
        //                ColorHex = "#ed8936",
        //                Count = servingTokens,
        //                Percentage = servingPct
        //            },
        //            new DashboardViewModel.TokenTrendItem
        //            {
        //                Status = "Completed",
        //                ColorHex = "#38a169",
        //                Count = completedTokens,
        //                Percentage = completedPct
        //            },
        //            new DashboardViewModel.TokenTrendItem
        //{
        //    Status = "Skipped",
        //    ColorHex = "#e53e3e",
        //    Count = skippedTokens,
        //    Percentage = skippedPct
        //},
        //new DashboardViewModel.TokenTrendItem
        //{
        //    Status = "Cancelled",
        //    ColorHex = "#718096",
        //    Count = cancelledTokens,
        //    Percentage = cancelledPct
        //}
        //        };

        //                // ============================================================
        //                // 11. BUILD QUALITY TARGETS
        //                // ============================================================
        //                viewModel.QualityTargets = new List<DashboardViewModel.QualityTargetItem>
        //                {
        //            new DashboardViewModel.QualityTargetItem
        //            {
        //                Name = "Average Wait Time",
        //                TargetValue = "< 10 min",
        //                CurrentValue = $"{Math.Round(avgWaitTime, 1)} min",
        //                IsMet = avgWaitTime < 10
        //            },
        //            new DashboardViewModel.QualityTargetItem
        //            {
        //                Name = "Average Service Time",
        //                TargetValue = "< 5 min",
        //                CurrentValue = $"{avgServiceTime} min",
        //                IsMet = avgServiceTime < 5
        //            },
        //            new DashboardViewModel.QualityTargetItem
        //            {
        //                Name = "SLA Compliance",
        //                TargetValue = "> 95%",
        //                CurrentValue = $"{slaCompliancePct}%",
        //                IsMet = slaCompliancePct >= 95
        //            },
        //            new DashboardViewModel.QualityTargetItem
        //            {
        //                Name = "Escalated Tokens",
        //                TargetValue = "< 2%",
        //                CurrentValue = $"{skippedPct}%",
        //                IsMet = skippedPct < 2
        //            },
        //            new DashboardViewModel.QualityTargetItem
        //            {
        //                Name = "Abandoned Tokens",
        //                TargetValue = "< 1%",
        //                CurrentValue = $"{cancelledPct}%",
        //                IsMet = cancelledPct < 1
        //            }
        //        };

        //                foreach (var target in viewModel.QualityTargets)
        //                {
        //                    target.StatusIcon = target.IsMet ? "✓" : "✗";
        //                    target.StatusClass = target.IsMet ? "green" : "red";
        //                }

        //                viewModel.GeneratedAt = DateTime.Now;

        //                // FIXED: Return the view with the model
        //                return Json(new { success = true, data = viewModel });
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.LogError(ex, "Error loading dashboard data: {Message}", ex.Message);
        //                // FIXED: Return an error view or throw
        //                return View("Error", new { message = "Unable to load dashboard data" });
        //            }
        //        }

        //        // ============================================================
        //        // HELPER METHODS
        //        // ============================================================

        //        private string GetTrend(int value)
        //        {
        //            if (value > 50) return "up";
        //            if (value > 20) return "stable";
        //            return "down";
        //        }

        private async Task<List<DashboardViewModel.RecentAlert>> GetRecentAlertsAsync()
        {
            var alerts = new List<DashboardViewModel.RecentAlert>();

            // Waiting too long
            var longWaiting = await _context.QueueTokens
                .Where(t => t.StatusId == 1 && t.EstimatedWaitMinutes > 20)
                .Take(5)
                .ToListAsync();

            foreach (var token in longWaiting)
            {
                alerts.Add(new DashboardViewModel.RecentAlert
                {
                    Severity = "Critical",
                    SeverityClass = "critical",
                    Icon = "fa-exclamation-circle",
                    IconColor = "#e53e3e",
                    RelatedEntity = token.TokenNumber,
                    Message = $"Waiting {token.EstimatedWaitMinutes} minutes",
                    AlertTime = DateTime.Now,
                    TimeDisplay = DateTime.Now.ToString("hh:mm tt"),
                    IsRead = false
                });
            }

            // Skipped tokens
            var skippedCount = await _context.QueueTokens
                .CountAsync(t => t.StatusId == 5);

            if (skippedCount > 0)
            {
                alerts.Add(new DashboardViewModel.RecentAlert
                {
                    Severity = "Warning",
                    SeverityClass = "warning",
                    Icon = "fa-exclamation-triangle",
                    IconColor = "#ed8936",
                    RelatedEntity = "System",
                    Message = $"{skippedCount} skipped tokens today",
                    AlertTime = DateTime.Now,
                    TimeDisplay = DateTime.Now.ToString("hh:mm tt"),
                    IsRead = false
                });
            }

            // Cancelled tokens
            var cancelledCount = await _context.QueueTokens
                .CountAsync(t => t.StatusId == 6);

            if (cancelledCount > 0)
            {
                alerts.Add(new DashboardViewModel.RecentAlert
                {
                    Severity = "Warning",
                    SeverityClass = "warning",
                    Icon = "fa-times-circle",
                    IconColor = "#718096",
                    RelatedEntity = "System",
                    Message = $"{cancelledCount} cancelled tokens today",
                    AlertTime = DateTime.Now,
                    TimeDisplay = DateTime.Now.ToString("hh:mm tt"),
                    IsRead = false
                });
            }

            return alerts;
        }
        //        private async Task<DashboardViewModel.ChartData> GetCounterChartDataAsync(DateTime todayStart, DateTime todayEnd)
        //        {
        //            var chartData = new DashboardViewModel.ChartData();

        //            // Generate hour labels (9 AM - 4 PM)
        //            for (int i = 9; i <= 16; i++)
        //            {
        //                chartData.Labels.Add(i >= 12 ? $"{i} PM" : $"{i} AM");
        //            }

        //            // Get counters with their QueueTokens
        //            var counters = await _context.Counters
        //                .Include(c => c.QueueTokens)
        //                .ToListAsync();

        //            var colors = new[]
        //            {
        //        new { Border = "#3182ce", Background = "rgba(49, 130, 206, 0.08)", Point = "#3182ce" },
        //        new { Border = "#ed8936", Background = "rgba(237, 137, 54, 0.08)", Point = "#ed8936" },
        //        new { Border = "#38a169", Background = "rgba(56, 161, 105, 0.08)", Point = "#38a169" },
        //        new { Border = "#805ad5", Background = "rgba(128, 90, 213, 0.08)", Point = "#805ad5" },
        //        new { Border = "#e53e3e", Background = "rgba(229, 62, 62, 0.08)", Point = "#e53e3e" }
        //    };

        //            int colorIndex = 0;
        //            foreach (var counter in counters.Take(5))
        //            {
        //                var hourlyData = new List<int>();

        //                for (int hour = 9; hour <= 16; hour++)
        //                {
        //                    var hourStart = todayStart.AddHours(hour);
        //                    var hourEnd = hourStart.AddHours(1);

        //                    // FIXED: Use CompletedTime (or CompletedAt - check your database)
        //                    var count = await _context.QueueTokens
        //                        .CountAsync(t => t.CounterId == counter.Id &&
        //                                         t.StatusId == 3 &&
        //                                         t.CompletedTime >= hourStart &&
        //                                         t.CompletedTime < hourEnd);

        //                    hourlyData.Add(count);
        //                }

        //                var color = colors[colorIndex % colors.Length];
        //                chartData.Datasets.Add(new DashboardViewModel.ChartDataset
        //                {
        //                    Label = $"C{colorIndex + 1}",
        //                    Data = hourlyData,
        //                    BorderColor = color.Border,
        //                    BackgroundColor = color.Background,
        //                    PointBackgroundColor = color.Point,
        //                    Tension = 0.3,
        //                    Fill = true,
        //                    PointRadius = 3,
        //                    BorderWidth = 2
        //                });

        //                colorIndex++;
        //            }

        //            return chartData;
        //        }

        public async Task<IActionResult> GetDashboardDataAsync()
        {
            try
            {
                var queuetokens = new List<QueueToken>();
                var today = DateOnly.FromDateTime(DateTime.Today);
                int deptId = Convert.ToInt32(User.FindFirst("DeptId")?.Value);
                int roleid = Convert.ToInt32(User.FindFirst("RoleId")?.Value);
                if (roleid == 1)
                {
                    queuetokens = await _context.QueueTokens.Include(x => x.Status).Where(x => x.QueueDate == today).ToListAsync();
                }
                else
                {
                    queuetokens = await _context.QueueTokens.Include(x => x.Status).Where(x => x.QueueDate == today && x.DepartmentId == deptId).ToListAsync();
                }
                var now = DateTime.Now;
                var todayStart = now.Date;
                var todayEnd = todayStart.AddDays(1);
                var viewModel = new DashboardViewModel();

                // ============================================================
                // 1. GET SUMMARY COUNTS
                // ============================================================
                var totalTokens = queuetokens.Count();
                var waitingTokens = queuetokens.Count(t => t.StatusId == 1);
                var calledTokens = queuetokens.Count(t => t.StatusId == 2);
                var scanningTokens = queuetokens.Count(t => t.StatusId == 3);
                var reportingTokens = queuetokens.Count(t => t.StatusId == 4);
                var completedTokens = queuetokens.Count(t => t.StatusId == 5);
                var skippedTokens = queuetokens.Count(t => t.StatusId == 6);
                var criticalTokens = queuetokens.Count(t => t.StatusId == 7);

                var todayNewTokens = queuetokens.Count(t => t.QueueDate == today);

                var activeCounters = await _context.Counters.CountAsync(c => c.IsActive);
                var totalDepartments = await _context.Departments.CountAsync(d => d.IsActive);
                var totalPatients = await _context.Patients.CountAsync(p => p.IsActive == true);
                var totalDoctors = await _context.Doctors.CountAsync(d => d.IsActive);

                // ============================================================
                // 2. GET PERFORMANCE METRICS
                // ============================================================
                // Average Wait Time
                var avgWaitTime = queuetokens
                    .Where(t => t.StatusId == 5 || t.StatusId == 2)
                    .Average(t => (double?)t.EstimatedWaitMinutes) ?? 0;

                // Average Service Time (from Called to Completed)
                //var serviceTimes = await _context.QueueTokens
                //    .Where(t => t.StatusId == 5 && t.CalledTime.HasValue && t.CompletedTime.HasValue)
                //    .Select(t => EF.Functions.DateDiffMinute(t.CalledTime, t.CompletedTime))
                //    .ToListAsync();

                //double avgServiceTime = 0;
                //if (serviceTimes.Any())
                //{
                //    avgServiceTime = Math.Round(serviceTimes.Average(), 1);
                //}
                double avgServiceTime = Math.Round(
    queuetokens
        .Where(t => t.StatusId == 4 &&
                    t.CalledTime.HasValue &&
                    t.CompletedTime.HasValue)
        .Select(t => (t.CompletedTime.Value - t.CalledTime.Value).TotalMinutes)
        .DefaultIfEmpty(0)
        .Average(),
    1
);
                // Longest Waiting
                var longestWaiting = queuetokens.Where(t => t.StatusId == 1).OrderByDescending(t => t.EstimatedWaitMinutes).Select(t => new { t.TokenNumber, t.EstimatedWaitMinutes }).FirstOrDefault();

                // SLA Compliance (wait time <= 15 minutes for Radiology)
                var slaCompliant = queuetokens.Count(t => t.StatusId == 5 && t.EstimatedWaitMinutes <= 15);
                var totalCompletedSLA = queuetokens.Count(t => t.StatusId == 5);
                var slaCompliancePct = totalCompletedSLA > 0 ? Math.Round((double)slaCompliant / totalCompletedSLA * 100, 1) : 0;

                // ============================================================
                // 3. CALCULATE PERCENTAGES
                // ============================================================
                viewModel.WaitingPercentage = totalTokens > 0 ? Math.Round((double)waitingTokens / totalTokens * 100, 1) : 0;
                viewModel.CalledPercentage = totalTokens > 0 ? Math.Round((double)calledTokens / totalTokens * 100, 1) : 0;
                viewModel.SkippedPercentage = totalTokens > 0 ? Math.Round((double)skippedTokens / totalTokens * 100, 1) : 0;
                viewModel.CompletedPercentage = totalTokens > 0 ? Math.Round((double)completedTokens / totalTokens * 100, 1) : 0;
                viewModel.CancelledPercentage = 0; // No cancelled status in schema
                viewModel.ScanningPercentage = totalTokens > 0 ? Math.Round((double)scanningTokens / totalTokens * 100, 1) : 0;
                viewModel.ReportingPercentage = totalTokens > 0 ? Math.Round((double)reportingTokens / totalTokens * 100, 1) : 0;
                viewModel.CriticalPercentage = totalTokens > 0 ? Math.Round((double)criticalTokens / totalTokens * 100, 1) : 0;
                // ============================================================
                // 4. GET LIVE QUEUE
                // ============================================================
                var liveTokens = queuetokens.Where(t => t.StatusId == 1 || t.StatusId == 2 || t.StatusId == 3 || t.StatusId == 4).OrderBy(t => t.PriorityLevel).ThenBy(t => t.IssuedTime).Take(20)
                    .Select(t => new DashboardViewModel.LiveTokens
                    {
                        Id = t.Id,
                        TokenNumber = t.TokenNumber,
                        CustomerName = t.CustomerName,
                        CounterId = t.CounterId,
                        CounterName = t.Counter != null ? t.Counter.CounterName : "Unassigned",
                        ServiceId = t.ServiceId,
                        Servicename = t.Service != null ? t.Service.ServiceName : "General",
                        StatusId = t.StatusId,
                        StatusName = t.Status.StatusName,
                        StatusClass = t.Status.StatusName,
                        WaitTimeMinutes = t.EstimatedWaitMinutes,
                        WaitTimeDisplay = t.EstimatedWaitMinutes.HasValue ? $"{t.EstimatedWaitMinutes} min" : "—",
                        QueueDate = t.QueueDate,
                        QueueDateDisplay = t.IssuedTime.ToString("hh:mm tt"),
                        PriorityLevel = t.PriorityLevel,
                        PriorityName = GetPriorityName(t.PriorityLevel),
                        PriorityColor = GetPriorityColor(t.PriorityLevel),
                        PatientName = t.Patient != null ? t.Patient.PatientName : null,
                        DoctorName = t.Doctor != null ? t.Doctor.FullName : null,
                        ModalityName = t.Modality != null ? t.Modality.ModalityName : null,
                        QueueType = t.QueueType
                    })
                    .ToList();

                // ============================================================
                // 5. GET COUNTER PERFORMANCE
                // ============================================================
                var counterPerformance = await _context.Counters
                    .Where(c => c.IsActive)
                    .Select(c => new DashboardViewModel.CounterPerformanceItem
                    {
                        CounterName = c.CounterName,
                        ServiceType = c.CounterName,
                        TokensServed = c.QueueTokens.Count(t => t.StatusId == 5),
                        TodayTokens = c.QueueTokens.Count(t => t.StatusId == 5 && t.QueueDate == today),
                        PercentageOfTotal = 0
                    })
                    .ToListAsync();

                var totalServed = counterPerformance.Sum(c => c.TokensServed);
                foreach (var counter in counterPerformance)
                {
                    counter.PercentageOfTotal = totalServed > 0
                        ? Math.Round((double)counter.TokensServed / totalServed * 100, 1)
                        : 0;
                    counter.Trend = GetTrend(counter.TokensServed);
                }
                // ============================================================
                // 6. GET DEPARTMENT PERFORMANCE
                // ============================================================
                var departmentPerformance = await _context.Departments.Where(d => d.IsActive)
                    .Select(d => new DashboardViewModel.DepartmentPerformanceItem
                    {
                        DepartmentName = d.DepartmentName,
                        TotalTokens = d.QueueTokens.Count(),
                        CompletedTokens = d.QueueTokens.Count(t => t.StatusId == 5),
                        WaitingTokens = d.QueueTokens.Count(t => t.StatusId == 1),
                        CompletionRate = d.QueueTokens.Any() ? Math.Round((double)d.QueueTokens.Count(t => t.StatusId == 5) / d.QueueTokens.Count() * 100, 1) : 0,
                        AverageWaitTime = d.QueueTokens.Where(t => t.StatusId == 5).Average(t => (double?)t.EstimatedWaitMinutes) ?? 0
                    })
                    .ToListAsync();

                // ============================================================
                // 7. GET RECENT ALERTS
                // ============================================================
                var recentAlerts = await GetRecentAlertsAsync();

                // ============================================================
                // 8. GET CHART DATA
                // ============================================================
                var chartData = await GetCounterChartDataAsync(todayStart, todayEnd);

                // ============================================================
                // 9. BUILD VIEW MODEL
                // ============================================================
                viewModel.TotalTokensIssued = totalTokens;
                viewModel.TokensWaiting = waitingTokens;
                viewModel.TokensCalled = calledTokens;
                viewModel.TokensSkipped = skippedTokens;
                viewModel.TokensCompleted = completedTokens;
                viewModel.TokensCancelled = 0;
                viewModel.TokensScanning = scanningTokens;
                viewModel.TokensReporting = reportingTokens;
                viewModel.TokensCritical = criticalTokens;
                viewModel.TodayNewTokens = todayNewTokens;
                viewModel.ActiveCounters = activeCounters;
                viewModel.TotalDepartments = totalDepartments;
                viewModel.TotalPatients = totalPatients;
                viewModel.TotalDoctors = totalDoctors;

                viewModel.AverageWaitTimeMinutes = Math.Round(avgWaitTime, 1);
                viewModel.AverageServiceTimeMinutes = avgServiceTime;
                viewModel.SLACompliancePercentage = slaCompliancePct;
                viewModel.SLATargetPercentage = 95;
                viewModel.SLAOnTarget = slaCompliancePct >= 95;
                viewModel.LongestWaitingMinutes = longestWaiting?.EstimatedWaitMinutes ?? 0;
                viewModel.LongestWaitingTokenId = longestWaiting?.TokenNumber ?? "N/A";

                viewModel.LiveToken = liveTokens;
                viewModel.CounterPerformance = counterPerformance;
                viewModel.DepartmentPerformance = departmentPerformance;
                viewModel.RecentAlerts = recentAlerts;
                viewModel.CounterChartData = chartData;

                // ============================================================
                // 10. BUILD TOKEN DISTRIBUTION
                // ============================================================
                viewModel.TokenDistribution = new List<DashboardViewModel.TokenDistributionItem>
                {
                    new DashboardViewModel.TokenDistributionItem
                    {
                        Status = "Waiting",
                        StatusClass = "waiting",
                        ColorHex = "#3182ce",
                        Count = waitingTokens,
                        Percentage = viewModel.WaitingPercentage
                    },
                    new DashboardViewModel.TokenDistributionItem
                    {
                        Status = "Called",
                        StatusClass = "called",
                        ColorHex = "#ed8936",
                        Count = calledTokens,
                        Percentage = viewModel.CalledPercentage
                    },
                    new DashboardViewModel.TokenDistributionItem
                    {
                        Status = "Scanning",
                        StatusClass = "service",
                        ColorHex = "#805ad5",
                        Count = scanningTokens,
                        Percentage = viewModel.ScanningPercentage
                    },
                    new DashboardViewModel.TokenDistributionItem
                    {
                        Status = "Reporting",
                        StatusClass = "reporting",
                        ColorHex = "#38a169",
                        Count = reportingTokens,
                        Percentage = viewModel.ReportingPercentage
                    },
                    new DashboardViewModel.TokenDistributionItem
                    {
                        Status = "Completed",
                        StatusClass = "completed",
                        ColorHex = "#27ae60",
                        Count = completedTokens,
                        Percentage = viewModel.CompletedPercentage
                    },
                    new DashboardViewModel.TokenDistributionItem
                    {
                        Status = "Skipped",
                        StatusClass = "skipped",
                        ColorHex = "#f5a623",
                        Count = skippedTokens,
                        Percentage = viewModel.SkippedPercentage
                    },
                    new DashboardViewModel.TokenDistributionItem
                    {
                        Status = "Critical",
                        StatusClass = "critical",
                        ColorHex = "#e53e3e",
                        Count = criticalTokens,
                        Percentage = viewModel.CriticalPercentage
                    }
                };

                // ============================================================
                // 11. BUILD TOKEN TREND
                // ============================================================
                viewModel.TokenTrend = new List<DashboardViewModel.TokenTrendItem>
                {
                    new DashboardViewModel.TokenTrendItem { Status = "Waiting", ColorHex = "#3182ce", Count = waitingTokens, Percentage = viewModel.WaitingPercentage },
                    new DashboardViewModel.TokenTrendItem { Status = "Called", ColorHex = "#ed8936", Count = calledTokens, Percentage = viewModel.CalledPercentage },
                    new DashboardViewModel.TokenTrendItem { Status = "Scanning", ColorHex = "#805ad5", Count = scanningTokens, Percentage = viewModel.ScanningPercentage },
                    new DashboardViewModel.TokenTrendItem { Status = "Reporting", ColorHex = "#38a169", Count = reportingTokens, Percentage = viewModel.ReportingPercentage },
                    new DashboardViewModel.TokenTrendItem { Status = "Completed", ColorHex = "#27ae60", Count = completedTokens, Percentage = viewModel.CompletedPercentage },
                    new DashboardViewModel.TokenTrendItem { Status = "Skipped", ColorHex = "#f5a623", Count = skippedTokens, Percentage = viewModel.SkippedPercentage },
                    new DashboardViewModel.TokenTrendItem { Status = "Critical", ColorHex = "#e53e3e", Count = criticalTokens, Percentage = viewModel.CriticalPercentage }
                };

                // ============================================================
                // 12. BUILD QUALITY TARGETS
                // ============================================================
                viewModel.QualityTargets = new List<DashboardViewModel.QualityTargetItem>
                {
                    new DashboardViewModel.QualityTargetItem
                    {
                        Name = "Average Wait Time",
                        TargetValue = "< 15 min",
                        CurrentValue = $"{Math.Round(avgWaitTime, 1)} min",
                        IsMet = avgWaitTime < 15
                    },
                    new DashboardViewModel.QualityTargetItem
                    {
                        Name = "Average Service Time",
                        TargetValue = "< 30 min",
                        CurrentValue = $"{avgServiceTime} min",
                        IsMet = avgServiceTime < 30
                    },
                    new DashboardViewModel.QualityTargetItem
                    {
                        Name = "SLA Compliance",
                        TargetValue = "> 95%",
                        CurrentValue = $"{slaCompliancePct}%",
                        IsMet = slaCompliancePct >= 95
                    },
                    new DashboardViewModel.QualityTargetItem
                    {
                        Name = "Critical Response",
                        TargetValue = "< 5 min",
                        CurrentValue = $"{criticalTokens} tokens",
                        IsMet = criticalTokens < 5
                    },
                    new DashboardViewModel.QualityTargetItem
                    {
                        Name = "Patient Satisfaction",
                        TargetValue = "> 90%",
                        CurrentValue = $"{viewModel.CompletedPercentage}%",
                        IsMet = viewModel.CompletedPercentage > 90
                    }
                };

                foreach (var target in viewModel.QualityTargets)
                {
                    target.StatusIcon = target.IsMet ? "✓" : "✗";
                    target.StatusClass = target.IsMet ? "green" : "red";
                }

                viewModel.GeneratedAt = DateTime.Now;

                return Json(new { success = true, data = viewModel });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard data: {Message}", ex.Message);
                throw;
            }
        }

        private string GetPriorityName(int priorityLevel)
        {
            return priorityLevel switch
            {
                1 => "Emergency",
                2 => "VIP",
                3 => "Normal",
                _ => "Normal"
            };
        }

        private string GetPriorityColor(int priorityLevel)
        {
            return priorityLevel switch
            {
                1 => "#e53e3e",
                2 => "#ed8936",
                3 => "#3182ce",
                _ => "#3182ce"
            };
        }

        private string GetTrend(int value)
        {
            if (value > 50) return "up";
            if (value > 20) return "stable";
            return "down";
        }

        //private List<DashboardViewModel.RecentAlert> GetSampleAlerts()
        //{
        //    return new List<DashboardViewModel.RecentAlert>
        //    {
        //        new DashboardViewModel.RecentAlert
        //        {
        //            Id = 1,
        //            Severity = "Critical",
        //            SeverityClass = "critical",
        //            Icon = "fa-exclamation-circle",
        //            IconColor = "#e53e3e",
        //            Message = "Token #CT001 waiting > 20 minutes",
        //            RelatedEntity = "Token #CT001",
        //            AlertTime = DateTime.Now.AddMinutes(-35),
        //            TimeDisplay = DateTime.Now.AddMinutes(-35).ToString("hh:mm tt"),
        //            IsRead = false
        //        },
        //        new DashboardViewModel.RecentAlert
        //        {
        //            Id = 2,
        //            Severity = "Critical",
        //            SeverityClass = "critical",
        //            Icon = "fa-exclamation-circle",
        //            IconColor = "#e53e3e",
        //            Message = "Counter 3 SLA exceeded",
        //            RelatedEntity = "Counter 3",
        //            AlertTime = DateTime.Now.AddMinutes(-40),
        //            TimeDisplay = DateTime.Now.AddMinutes(-40).ToString("hh:mm tt"),
        //            IsRead = false
        //        },
        //        new DashboardViewModel.RecentAlert
        //        {
        //            Id = 3,
        //            Severity = "Warning",
        //            SeverityClass = "warning",
        //            Icon = "fa-exclamation-triangle",
        //            IconColor = "#ed8936",
        //            Message = "5 critical tokens waiting",
        //            RelatedEntity = "System",
        //            AlertTime = DateTime.Now.AddMinutes(-45),
        //            TimeDisplay = DateTime.Now.AddMinutes(-45).ToString("hh:mm tt"),
        //            IsRead = false
        //        },
        //        new DashboardViewModel.RecentAlert
        //        {
        //            Id = 4,
        //            Severity = "Warning",
        //            SeverityClass = "warning",
        //            Icon = "fa-exclamation-triangle",
        //            IconColor = "#ed8936",
        //            Message = "High waiting time at Counter 2",
        //            RelatedEntity = "Counter 2",
        //            AlertTime = DateTime.Now.AddMinutes(-50),
        //            TimeDisplay = DateTime.Now.AddMinutes(-50).ToString("hh:mm tt"),
        //            IsRead = false
        //        },
        //        new DashboardViewModel.RecentAlert
        //        {
        //            Id = 5,
        //            Severity = "Info",
        //            SeverityClass = "info",
        //            Icon = "fa-info-circle",
        //            IconColor = "#3182ce",
        //            Message = "New token issued - US001",
        //            RelatedEntity = "Token US001",
        //            AlertTime = DateTime.Now.AddMinutes(-55),
        //            TimeDisplay = DateTime.Now.AddMinutes(-55).ToString("hh:mm tt"),
        //            IsRead = false
        //        }
        //    };
        //}

        private async Task<DashboardViewModel.ChartData> GetCounterChartDataAsync(
            DateTime todayStart,
            DateTime todayEnd)
        {
            var chartData = new DashboardViewModel.ChartData();

            // Generate hour labels (9 AM - 4 PM)
            for (int i = 9; i <= 16; i++)
            {
                chartData.Labels.Add(i >= 12 ? $"{i} PM" : $"{i} AM");
            }

            // Get counters with their QueueTokens
            var counters = await _context.Counters
                .Where(c => c.IsActive)
                .Include(c => c.QueueTokens)
                .ToListAsync();

            var colors = new[]
            {
                new { Border = "#3182ce", Background = "rgba(49, 130, 206, 0.08)", Point = "#3182ce" },
                new { Border = "#ed8936", Background = "rgba(237, 137, 54, 0.08)", Point = "#ed8936" },
                new { Border = "#38a169", Background = "rgba(56, 161, 105, 0.08)", Point = "#38a169" },
                new { Border = "#805ad5", Background = "rgba(128, 90, 213, 0.08)", Point = "#805ad5" },
                new { Border = "#e53e3e", Background = "rgba(229, 62, 62, 0.08)", Point = "#e53e3e" }
            };

            int colorIndex = 0;
            foreach (var counter in counters.Take(5))
            {
                var hourlyData = new List<int>();

                for (int hour = 9; hour <= 16; hour++)
                {
                    var hourStart = todayStart.AddHours(hour);
                    var hourEnd = hourStart.AddHours(1);

                    var count = await _context.QueueTokens
                        .CountAsync(t => t.CounterId == counter.Id &&
                                         t.StatusId == 5 &&
                                         t.CompletedTime >= hourStart &&
                                         t.CompletedTime < hourEnd);

                    hourlyData.Add(count);
                }

                var color = colors[colorIndex % colors.Length];
                chartData.Datasets.Add(new DashboardViewModel.ChartDataset
                {
                    Label = $"C{colorIndex + 1}",
                    Data = hourlyData,
                    BorderColor = color.Border,
                    BackgroundColor = color.Background,
                    PointBackgroundColor = color.Point,
                    Tension = 0.3,
                    Fill = true,
                    PointRadius = 3,
                    BorderWidth = 2
                });

                colorIndex++;
            }

            return chartData;
        }
    }
}
