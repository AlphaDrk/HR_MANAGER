using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeWebbApi.Repositories;
using EmployeeWebbApi.DTO;
using EmployeeWebbApi.Authorization;
using Microsoft.EntityFrameworkCore;
using EmployeeWebbApi.Data;

namespace EmployeeWebbApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(AppDbContext context, ILogger<AnalyticsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("dashboard")]
        [PermissionRequired(Permissions.ViewAnalytics)]
        public async Task<ActionResult<AnalyticsDTO>> GetDashboard()
        {
            try
            {
                var totalEmployees = await _context.Employees.CountAsync();
                var totalDepartments = await _context.Departments.CountAsync();

                var employeesByDept = await _context.Employees
                    .GroupBy(e => e.DepartmentId)
                    .Select(g => new { DepartmentId = g.Key, Count = g.Count() })
                    .ToListAsync();

                var deptNames = await _context.Departments
                    .ToDictionaryAsync(d => d.DepartmentId, d => d.DepartmentName ?? $"Dept {d.DepartmentId}");

                var employeesByDepartment = employeesByDept.ToDictionary(
                    e => deptNames.GetValueOrDefault(e.DepartmentId, $"Dept {e.DepartmentId}"),
                    e => e.Count
                );

                var totalLeaves = await _context.Leaves.CountAsync();
                var approvedLeaves = await _context.Leaves.CountAsync(l => l.Status == "Approved");
                var absenteeismRate = totalLeaves > 0 ? (double)approvedLeaves / totalLeaves * 100 : 0;

                var evaluations = await _context.PerformanceEvaluations
                    .Where(pe => pe.PerformanceRating > 0)
                    .ToListAsync();
                var avgRating = evaluations.Any() 
                    ? evaluations.Average(pe => (double)pe.PerformanceRating) 
                    : 0;

                var activeProjects = await _context.Projects
                    .CountAsync(p => p.Status == "En cours" || p.Status == "In Progress");

                var pendingLeaves = await _context.Leaves
                    .CountAsync(l => l.Status == "Pending");

                var upcomingTrainings = await _context.Trainings
                    .CountAsync(t => t.StartDate >= DateTime.Now);

                var thisMonth = DateTime.Now;
                var firstDayOfMonth = new DateTime(thisMonth.Year, thisMonth.Month, 1);
                var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

                var totalPayroll = await _context.Payrolls
                    .Where(p => p.PayDate >= firstDayOfMonth && p.PayDate <= lastDayOfMonth)
                    .SumAsync(p => p.NetSalary);

                return Ok(new AnalyticsDTO
                {
                    TotalEmployees = totalEmployees,
                    TotalDepartments = totalDepartments,
                    EmployeesByDepartment = employeesByDepartment,
                    AbsenteeismRate = absenteeismRate,
                    AveragePerformanceRating = avgRating,
                    ActiveProjects = activeProjects,
                    PendingLeaves = pendingLeaves,
                    UpcomingTrainings = upcomingTrainings,
                    TotalPayrollThisMonth = totalPayroll
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving analytics dashboard");
                return StatusCode(500, new { message = "An error occurred while retrieving analytics", code = "INTERNAL_ERROR" });
            }
        }
    }
}
