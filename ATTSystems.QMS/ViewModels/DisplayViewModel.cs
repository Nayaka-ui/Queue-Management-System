namespace ATTSystems.QMS.ViewModels
{
    public class DisplayViewModel
    {
        public DisplayViewModel()
        {
            CurrentTokens = new List<CurrentToken>();
            NextServeTokens = new List<NextServeToken>();
            CounterStatu = new List<CounterStatus>();
        }

        public string DepartmentName { get; set; }
        public string DepartmentVideoUrl { get; set; }
        public string HospitalName { get; set; }
        public DateTime CurrentDateTime { get; set; }
        public string CurrentDateTimeDisplay => CurrentDateTime.ToString("dd MMM yyyy hh:mm:ss tt");

        public List<CurrentToken> CurrentTokens { get; set; }
        public List<NextServeToken> NextServeTokens { get; set; }
        public List<CounterStatus> CounterStatu { get; set; }

        public class CurrentToken
        {
            public string? TokenNumber { get; set; }
            public string? CounterName { get; set; }
            public int? RoomNumber { get; set; }
            public string? DepartmentName { get; set; }
            public string? Status { get; set; }
            public string? StatusColor { get; set; }
            public bool IsEmergency { get; set; }
            public bool IsVIP { get; set; }
            public string? PatientName { get; set; }
            public DateOnly? QueueDate { get; set; }
            public string? Doctor { get; set; }
        }

        public class NextServeToken
        {
            public string? TokenNumber { get; set; }
            public string? CounterName { get; set; }
            public int? RoomNumber { get; set; }
            public string? DepartmentName { get; set; }
            public int Priority { get; set; }
            public string? PriorityName { get; set; }
            public bool IsEmergency { get; set; }
            public bool IsVIP { get; set; }
        }
        public class CounterStatus
        {
            public string CounterName { get; set; }
            public string Status { get; set; }
            public string CurrentToken { get; set; }
        }
    }
}
