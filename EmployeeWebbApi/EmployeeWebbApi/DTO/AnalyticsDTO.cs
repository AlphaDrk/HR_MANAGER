namespace EmployeeWebbApi.DTO
{
    public class AnalyticsDTO
    {
        public int TotalEmployees { get; set; }
        public int TotalDepartments { get; set; }
        public Dictionary<string, int> EmployeesByDepartment { get; set; } = new();
        public double AbsenteeismRate { get; set; }
        public double AveragePerformanceRating { get; set; }
        public int ActiveProjects { get; set; }
        public int PendingLeaves { get; set; }
        public int UpcomingTrainings { get; set; }
        public decimal TotalPayrollThisMonth { get; set; }
    }
}

