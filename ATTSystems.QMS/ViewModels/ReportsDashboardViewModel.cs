using ATTSystems.QMS.Models;

namespace ATTSystems.QMS.ViewModels
{
    public class ReportsDashboardViewModel
    {
        // Date Range
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        // KPI Metrics
        public int TotalTokens { get; set; }
        public int WaitingCount { get; set; }
        public int CalledCount { get; set; }
        public int ServingCount { get; set; }
        public int CompletedCount { get; set; }
        public int SkippedCount { get; set; }
        public double AvgWaitTime { get; set; }
        public double AvgServiceTime { get; set; }

        // Reports
        public List<DepartmentReportViewModel> DepartmentReport { get; set; } = new();
        public List<ServiceReportViewModel> ServiceReport { get; set; } = new();
        public List<CounterReportViewModel> CounterReport { get; set; } = new();
        public List<PriorityReportViewModel> PriorityReport { get; set; } = new();
        public List<ModalityMixViewModel> ModalityMix { get; set; } = new();
        public List<PatientTypeViewModel> PatientTypeReport { get; set; } = new();

        // Turnaround Time
        public List<TurnaroundTimeViewModel> TurnaroundTime { get; set; } = new();

        // Critical Results
        public List<CriticalResultViewModel> CriticalResults { get; set; } = new();

        // Studies Waiting
        public List<StudiesWaitingViewModel> StudiesWaiting { get; set; } = new();

        // Bottlenecks
        public List<BottleneckViewModel> Bottlenecks { get; set; } = new();

        // Recent Queues
        public List<QueueToken> RecentQueues { get; set; } = new();

        // Filter options
        public List<Department> Departments { get; set; } = new();
        public List<QueueStatus> Statuses { get; set; } = new();

        // Selected filters
        public int? SelectedDepartmentId { get; set; }
        public int? SelectedStatusId { get; set; }
    }

    public class DepartmentReportViewModel
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int Total { get; set; }
        public int Waiting { get; set; }
        public int Called { get; set; }
        public int Serving { get; set; }
        public int Completed { get; set; }
        public int Skipped { get; set; }
        public double AvgWaitTime { get; set; }
        public int Scanning { get; set; }      // NEW
        public int Reporting { get; set; }
        public int Critical { get; set; }
    }

    public class ServiceReportViewModel
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public int Total { get; set; }
        public int Waiting { get; set; }
        public int Scanning { get; set; }
        public int Reporting { get; set; }
        public int Completed { get; set; }
        public int Skipped { get; set; }
        public int Critical { get; set; }
    }

    public class CounterReportViewModel
    {
        public int CounterId { get; set; }
        public string CounterName { get; set; }
        public int Total { get; set; }
        public int Waiting { get; set; }
        public int Called { get; set; }
        public int Scanning { get; set; }
        public int Reporting { get; set; }
        public int Completed { get; set; }
        public int Skipped { get; set; }
        public int Critical { get; set; }
    }

    public class PriorityReportViewModel
    {
        public string PriorityName { get; set; }
        public int Total { get; set; }
        public int Waiting { get; set; }
        public int Called { get; set; }
        public int Scanning { get; set; }
        public int Reporting { get; set; }
        public int Completed { get; set; }
        public int Skipped { get; set; }
        public int Critical { get; set; }
        public int PriorityOrder { get; set; }
    }

    public class ModalityMixViewModel
    {
        public string ModalityName { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class PatientTypeViewModel
    {
        public string Type { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class TurnaroundTimeViewModel
    {
        public string Month { get; set; }
        public double ActualTAT { get; set; }
        public double TargetTAT { get; set; }
        public int StudiesCompleted { get; set; }
        public double Variance { get; set; }
    }

    public class CriticalResultViewModel
    {
        public long TokenId { get; set; }
        public string TokenNumber { get; set; }
        public string PatientName { get; set; }
        public string DepartmentName { get; set; }
        public string PriorityType { get; set; }
        public DateTime IssuedTime { get; set; }
        public string StatusName { get; set; }
        public string ActionRequired { get; set; }
        public int WaitTimeMinutes { get; set; }
    }

    public class StudiesWaitingViewModel
    {
        public long TokenId { get; set; }
        public string TokenNumber { get; set; }
        public string DepartmentName { get; set; }
        public string PriorityType { get; set; }
        public DateTime IssuedTime { get; set; }
        public int WaitTimeMinutes { get; set; }
    }

    public class BottleneckViewModel
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int WaitingCount { get; set; }
        public double AvgWaitTime { get; set; }
        public int CriticalCount { get; set; }
    }
}
