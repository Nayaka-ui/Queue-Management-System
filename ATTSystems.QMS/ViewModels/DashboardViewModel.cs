using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using static ATTSystems.QMS.ViewModels.DashboardViewModel;

namespace ATTSystems.QMS.ViewModels
{
    //public class DashboardViewModel
    //{
    //    public DashboardViewModel()
    //    {
    //        LiveToken = new List<LiveTokens>();
    //        TokenDistribution = new List<TokenDistributionItem>();
    //        CounterPerformance = new List<CounterPerformanceItem>();
    //        RecentAlerts = new List<RecentAlert>();
    //        QualityTargets = new List<QualityTargetItem>();
    //        TokenTrend = new List<TokenTrendItem>();
    //        CounterChartData = new ChartData();
    //    }
    //    // ============================================================
    //    // SUMMARY STATISTICS
    //    // ============================================================
    //    public int Id { get; set; }
    //    public int? TotalTokenIssued { get; set; }
    //    public int? TotalTokenWaiting { get; set; }
    //    public int? TotalTokenInProgress { get; set; }
    //    public int? TotalTokenInService { get; set; }
    //    public int? TotalTokenCompleted { get; set; }
    //    public int? TotalTokenEscalated { get; set; }
    //    public int? TotalTokenServed { get; set; }
    //    public int? TotalTokenAbandoned { get; set; }
    //    public int? TodayNewTokens { get; set; }
    //    public int? ActiveCounters { get; set; }

    //    public int? TotalTokenCalled { get; set; }
    //    public int? TotalTokenSkipped { get; set; }
    //    public int? TotalTokenCancelled { get; set; }
    //    // ============================================================
    //    // PERFORMANCE METRICS
    //    // ============================================================
    //    public double? AverageWaitTimeMinutes { get; set; }
    //    public double? AverageServiceTimeMinutes { get; set; }
    //    public double? SLACompliancePercentage { get; set; }
    //    public double? SLATargetPercentage { get; set; }
    //    public bool? SLAOnTarget { get; set; }
    //    public double? LongestWaitingMinutes { get; set; }
    //    public string? LongestWaitingTokenId { get; set; }
    //    // ============================================================
    //    // COLLECTIONS
    //    // ============================================================
    //    public List<LiveTokens> LiveToken { get; set; }
    //    public List<TokenDistributionItem> TokenDistribution { get; set; }
    //    public List<CounterPerformanceItem> CounterPerformance { get; set; }
    //    public List<RecentAlert> RecentAlerts { get; set; }
    //    public List<QualityTargetItem> QualityTargets { get; set; }
    //    public List<TokenTrendItem> TokenTrend { get; set; }
    //    public ChartData CounterChartData { get; set; }
    //    // ============================================================
    //    // TIMESTAMP
    //    // ============================================================
    //    public DateTime? GeneratedAt { get; set; }
    //    public string? GeneratedAtDisplay => GeneratedAt?.ToString("hh:mm:ss tt");
    //    // 1. LIVE TOKENS (Queue)
    //    public class LiveTokens
    //    {
    //        public int Id { get; set; }
    //        public string? TokenNumber { get; set; }
    //        public string? Name { get; set; }
    //        public int? CounterId { get; set; }
    //        public string? CounterName { get; set; }
    //        public int? ServiceId { get; set; }
    //        public string? Servicename { get; set; }
    //        public int? StatusId { get; set; }
    //        public string? StatusName { get; set; }
    //        public string? StatusClass { get; set; } // "waiting", "service", "completed", "escalated"
    //        public int? WaitTimeMinutes { get; set; }
    //        public string? WaitTimeDisplay { get; set; }
    //        public DateOnly? QueueDate { get; set; }
    //        public string? QueueDateDisplay { get; set; }
    //        public int? Priority { get; set; }
    //        public string? CustomerName { get; set; }
    //    }
    //    // 2. TOKEN DISTRIBUTION
    //    public class TokenDistributionItem
    //    {
    //        public string? Status { get; set; } // Waiting, In Service, Completed, Escalated
    //        public string? StatusClass { get; set; }
    //        public string? ColorHex { get; set; }
    //        public int Count { get; set; }
    //        public double Percentage { get; set; }
    //    }
    //    // 3. COUNTER PERFORMANCE
    //    public class CounterPerformanceItem
    //    {
    //        public string? CounterName { get; set; }
    //        public string? ServiceType { get; set; }
    //        public int TokensServed { get; set; }
    //        public double PercentageOfTotal { get; set; }
    //        public string? Trend { get; set; } // "up", "down", "stable"
    //        public int? TrendValue { get; set; } // Percentage change
    //    }
    //    // 4. RECENT ALERTS
    //    public class RecentAlert
    //    {
    //        public int Id { get; set; }
    //        public string? Severity { get; set; } // "Critical", "Warning", "Info"
    //        public string? SeverityClass { get; set; } // "critical", "warning", "info"
    //        public string? Icon { get; set; }
    //        public string? IconColor { get; set; }
    //        public string? Message { get; set; }
    //        public string? Details { get; set; }
    //        public string? RelatedEntity { get; set; }
    //        public DateTime? AlertTime { get; set; }
    //        public string? TimeDisplay { get; set; }
    //        public bool IsRead { get; set; }
    //    }
    //    // 5. QUALITY TARGETS
    //    public class QualityTargetItem
    //    {
    //        public string? Name { get; set; }
    //        public string? TargetValue { get; set; }
    //        public string? CurrentValue { get; set; }
    //        public bool IsMet { get; set; }
    //        public string? StatusIcon { get; set; } // "✓" or "✗"
    //        public string? StatusClass { get; set; } // "green" or "red"
    //    }
    //    // 6. TOKEN TREND
    //    public class TokenTrendItem
    //    {
    //        public string? Status { get; set; }
    //        public string? ColorHex { get; set; }
    //        public int Count { get; set; }
    //        public double Percentage { get; set; }
    //    }
    //    // 7. CHART DATA
    //    public class ChartData
    //    {
    //        public ChartData()
    //        {
    //            Labels = new List<string>();
    //            Datasets = new List<ChartDataset>();
    //        }

    //        public List<string> Labels { get; set; }
    //        public List<ChartDataset> Datasets { get; set; }
    //    }
    //    public class ChartDataset
    //    {
    //        public string? Label { get; set; }
    //        public List<int> Data { get; set; } = new List<int>();
    //        public string? BorderColor { get; set; }
    //        public string? BackgroundColor { get; set; }
    //        public double Tension { get; set; } = 0.3;
    //        public bool Fill { get; set; } = true;
    //        public int PointRadius { get; set; } = 3;
    //        public string? PointBackgroundColor { get; set; }
    //        public int BorderWidth { get; set; } = 2;
    //    }
    //}
    public class DashboardViewModel
    {
        public DashboardViewModel()
        {
            LiveToken = new List<LiveTokens>();
            TokenDistribution = new List<TokenDistributionItem>();
            CounterPerformance = new List<CounterPerformanceItem>();
            RecentAlerts = new List<RecentAlert>();
            QualityTargets = new List<QualityTargetItem>();
            TokenTrend = new List<TokenTrendItem>();
            CounterChartData = new ChartData();
            DepartmentPerformance = new List<DepartmentPerformanceItem>();
        }

        // ============================================================
        // SUMMARY STATISTICS
        // ============================================================
        public int TotalTokensIssued { get; set; }
        public int TokensWaiting { get; set; }
        public int TokensCalled { get; set; }
        public int TokensSkipped { get; set; }
        public int TokensCompleted { get; set; }
        public int TokensCancelled { get; set; }
        public int TokensScanning { get; set; }
        public int TokensReporting { get; set; }
        public int TokensCritical { get; set; }
        public int TodayNewTokens { get; set; }
        public int ActiveCounters { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }

        // ============================================================
        // PERFORMANCE METRICS
        // ============================================================
        public double AverageWaitTimeMinutes { get; set; }
        public double AverageServiceTimeMinutes { get; set; }
        public double SLACompliancePercentage { get; set; }
        public double SLATargetPercentage { get; set; }
        public bool SLAOnTarget { get; set; }
        public double LongestWaitingMinutes { get; set; }
        public string LongestWaitingTokenId { get; set; }

        // ============================================================
        // PERCENTAGES
        // ============================================================
        public double WaitingPercentage { get; set; }
        public double CalledPercentage { get; set; }
        public double SkippedPercentage { get; set; }
        public double CompletedPercentage { get; set; }
        public double CancelledPercentage { get; set; }
        public double ScanningPercentage { get; set; }
        public double ReportingPercentage { get; set; }
        public double CriticalPercentage { get; set; }

        // ============================================================
        // COLLECTIONS
        // ============================================================
        public List<LiveTokens> LiveToken { get; set; }
        public List<TokenDistributionItem> TokenDistribution { get; set; }
        public List<CounterPerformanceItem> CounterPerformance { get; set; }
        public List<RecentAlert> RecentAlerts { get; set; }
        public List<QualityTargetItem> QualityTargets { get; set; }
        public List<TokenTrendItem> TokenTrend { get; set; }
        public ChartData CounterChartData { get; set; }
        public List<DepartmentPerformanceItem> DepartmentPerformance { get; set; }

        // ============================================================
        // TIMESTAMP
        // ============================================================
        public DateTime GeneratedAt { get; set; }
        public string GeneratedAtDisplay => GeneratedAt.ToString("hh:mm:ss tt");

        // ============================================================
        // NESTED CLASSES
        // ============================================================

        public class LiveTokens
        {
            public long Id { get; set; }
            public string TokenNumber { get; set; }
            public string CustomerName { get; set; }
            public int? CounterId { get; set; }
            public string CounterName { get; set; }
            public int? ServiceId { get; set; }
            public string Servicename { get; set; }
            public int StatusId { get; set; }
            public string StatusName { get; set; }
            public string StatusClass { get; set; }
            public int? WaitTimeMinutes { get; set; }
            public string WaitTimeDisplay { get; set; }
            public DateOnly? QueueDate { get; set; }
            public string QueueDateDisplay { get; set; }
            public int PriorityLevel { get; set; }
            public string PriorityName { get; set; }
            public string PriorityColor { get; set; }
            public string PatientName { get; set; }
            public string DoctorName { get; set; }
            public string ModalityName { get; set; }
            public string QueueType { get; set; }
        }

        public class TokenDistributionItem
        {
            public string Status { get; set; }
            public string StatusClass { get; set; }
            public string ColorHex { get; set; }
            public int Count { get; set; }
            public double Percentage { get; set; }
        }

        public class CounterPerformanceItem
        {
            public string CounterName { get; set; }
            public string ServiceType { get; set; }
            public int TokensServed { get; set; }
            public double PercentageOfTotal { get; set; }
            public string Trend { get; set; }
            public int TodayTokens { get; set; }
        }

        public class DepartmentPerformanceItem
        {
            public string DepartmentName { get; set; }
            public int TotalTokens { get; set; }
            public int CompletedTokens { get; set; }
            public int WaitingTokens { get; set; }
            public double CompletionRate { get; set; }
            public double AverageWaitTime { get; set; }
        }

        public class RecentAlert
        {
            public int Id { get; set; }
            public string Severity { get; set; }
            public string SeverityClass { get; set; }
            public string Icon { get; set; }
            public string IconColor { get; set; }
            public string Message { get; set; }
            public string Details { get; set; }
            public string RelatedEntity { get; set; }
            public DateTime AlertTime { get; set; }
            public string TimeDisplay { get; set; }
            public bool IsRead { get; set; }
        }

        public class QualityTargetItem
        {
            public string Name { get; set; }
            public string TargetValue { get; set; }
            public string CurrentValue { get; set; }
            public bool IsMet { get; set; }
            public string StatusIcon { get; set; }
            public string StatusClass { get; set; }
        }

        public class TokenTrendItem
        {
            public string Status { get; set; }
            public string ColorHex { get; set; }
            public int Count { get; set; }
            public double Percentage { get; set; }
        }

        public class ChartData
        {
            public ChartData()
            {
                Labels = new List<string>();
                Datasets = new List<ChartDataset>();
            }
            public List<string> Labels { get; set; }
            public List<ChartDataset> Datasets { get; set; }
        }

        public class ChartDataset
        {
            public ChartDataset()
            {
                Data = new List<int>();
            }
            public string Label { get; set; }
            public List<int> Data { get; set; }
            public string BorderColor { get; set; }
            public string BackgroundColor { get; set; }
            public double Tension { get; set; } = 0.3;
            public bool Fill { get; set; } = true;
            public int PointRadius { get; set; } = 3;
            public string PointBackgroundColor { get; set; }
            public int BorderWidth { get; set; } = 2;
        }
    }
}