namespace BlazorApp2.Services
{
    public interface IDashboardServices
    {
        Task<DashboardStats> GetDashboardStats();
        Task<List<EmployeeByDepartment>> GetEmployeesByDepartment();
        Task<List<MonthlyHiring>> GetMonthlyHiringTrend();
        Task<LeaveStats> GetLeaveStatistics();
    }

    public class DashboardStats
    {
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int TotalDepartments { get; set; }
        public int PendingLeaves { get; set; }
        public int ContractsExpiringThisMonth { get; set; }
        public int UpcomingTrainings { get; set; }
        public decimal AverageSalary { get; set; }
        public double AveragePerformanceRating { get; set; }
    }

    public class EmployeeByDepartment
    {
        public string DepartmentName { get; set; } = "";
        public int Count { get; set; }
    }

    public class MonthlyHiring
    {
        public string Month { get; set; } = "";
        public int Count { get; set; }
    }

    public class LeaveStats
    {
        public int TotalLeaves { get; set; }
        public int Approved { get; set; }
        public int Pending { get; set; }
        public int Rejected { get; set; }
    }
}
