using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using EmployeeWebbApi.Data;
using EmployeeWebbApi.Authorization;

namespace EmployeeWebbApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : BaseApiController
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(AppDbContext context, ILogger<DashboardController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("stats")]
        [PermissionRequired(Permissions.ViewAnalytics)]
        public async Task<ActionResult<DashboardStats>> GetStats()
        {
            try
            {
                var totalEmployees = await _context.Employees.CountAsync();
                var activeEmployees = await _context.Employees.CountAsync(e => e.Status == "Active");
                var totalDepartments = await _context.Departments.CountAsync();
                var pendingLeaves = await _context.Leaves.CountAsync(l => l.Status == "Pending");
                
                var currentDate = DateTime.Now;
                var endOfMonth = new DateTime(currentDate.Year, currentDate.Month, DateTime.DaysInMonth(currentDate.Year, currentDate.Month));
                var contractsExpiring = await _context.Contracts
                    .CountAsync(c => c.EndDate.HasValue && c.EndDate.Value <= endOfMonth && c.EndDate.Value >= currentDate);

                var upcomingTrainings = await _context.Trainings
                    .CountAsync(t => t.StartDate >= currentDate && t.StartDate <= currentDate.AddMonths(1));

                var avgSalary = await _context.Employees
                    .Where(e => e.Salary.HasValue)
                    .AverageAsync(e => (decimal?)e.Salary) ?? 0;

                var avgRating = await _context.PerformanceEvaluations
                    .AverageAsync(p => (double?)p.PerformanceRating) ?? 0;

                return Ok(new DashboardStats
                {
                    TotalEmployees = totalEmployees,
                    ActiveEmployees = activeEmployees,
                    TotalDepartments = totalDepartments,
                    PendingLeaves = pendingLeaves,
                    ContractsExpiringThisMonth = contractsExpiring,
                    UpcomingTrainings = upcomingTrainings,
                    AverageSalary = avgSalary,
                    AveragePerformanceRating = avgRating
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving dashboard stats");
                return StatusCode(500, new { message = "An error occurred while retrieving dashboard statistics", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("employees-by-department")]
        [PermissionRequired(Permissions.ViewAnalytics)]
        public async Task<ActionResult<List<EmployeeByDepartment>>> GetEmployeesByDepartment()
        {
            try
            {
                var data = await _context.Employees
                    .GroupBy(e => e.Department!.DepartmentName)
                    .Select(g => new EmployeeByDepartment
                    {
                        DepartmentName = g.Key,
                        Count = g.Count()
                    })
                    .ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employees by department");
                return StatusCode(500, new { message = "An error occurred while retrieving department statistics", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("monthly-hiring")]
        [PermissionRequired(Permissions.ViewAnalytics)]
        public async Task<ActionResult<List<MonthlyHiring>>> GetMonthlyHiringTrend()
        {
            try
            {
                var sixMonthsAgo = DateTime.Now.AddMonths(-6);
                var data = await _context.Employees
                    .Where(e => e.HireDate >= sixMonthsAgo)
                    .GroupBy(e => new { e.HireDate.Year, e.HireDate.Month })
                    .Select(g => new MonthlyHiring
                    {
                        Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                        Count = g.Count()
                    })
                    .OrderBy(m => m.Month)
                    .ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving monthly hiring trend");
                return StatusCode(500, new { message = "An error occurred while retrieving hiring trends", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("leave-stats")]
        [PermissionRequired(Permissions.ViewAnalytics)]
        public async Task<ActionResult<LeaveStats>> GetLeaveStatistics()
        {
            try
            {
                var total = await _context.Leaves.CountAsync();
                var approved = await _context.Leaves.CountAsync(l => l.Status == "Approved");
                var pending = await _context.Leaves.CountAsync(l => l.Status == "Pending");
                var rejected = await _context.Leaves.CountAsync(l => l.Status == "Rejected");

                return Ok(new LeaveStats
                {
                    TotalLeaves = total,
                    Approved = approved,
                    Pending = pending,
                    Rejected = rejected
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving leave statistics");
                return StatusCode(500, new { message = "An error occurred while retrieving leave statistics", code = "INTERNAL_ERROR" });
            }
        }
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
