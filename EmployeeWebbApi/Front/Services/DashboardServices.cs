using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class DashboardServices : IDashboardServices
    {
        private readonly HttpClient _httpClient;

        public DashboardServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<DashboardStats> GetDashboardStats()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<DashboardStats>("/api/Dashboard/stats");
                return response ?? new DashboardStats();
            }
            catch
            {
                return new DashboardStats();
            }
        }

        public async Task<List<EmployeeByDepartment>> GetEmployeesByDepartment()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<EmployeeByDepartment>>("/api/Dashboard/employees-by-department");
                return response ?? new List<EmployeeByDepartment>();
            }
            catch
            {
                return new List<EmployeeByDepartment>();
            }
        }

        public async Task<List<MonthlyHiring>> GetMonthlyHiringTrend()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<MonthlyHiring>>("/api/Dashboard/monthly-hiring");
                return response ?? new List<MonthlyHiring>();
            }
            catch
            {
                return new List<MonthlyHiring>();
            }
        }

        public async Task<LeaveStats> GetLeaveStatistics()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<LeaveStats>("/api/Dashboard/leave-stats");
                return response ?? new LeaveStats();
            }
            catch
            {
                return new LeaveStats();
            }
        }
    }
}
