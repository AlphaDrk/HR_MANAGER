using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using EmployeeWebbApi.Data;
using EmployeeWebbApi.Repositories;
using MesClasses.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeWebbApi.IntegrationTests.Performance
{
    /// <summary>
    /// Performance benchmarks for database operations
    /// Run with: dotnet run -c Release --project EmployeeWebbApi.IntegrationTests
    /// </summary>
    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 3, iterationCount: 5)]
    public class DatabasePerformanceBenchmarks
    {
        private AppDbContext _context;
        private List<Department> _testDepartments;
        private List<Employee> _testEmployees;

        [GlobalSetup]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "BenchmarkDb")
                .Options;
            
            _context = new AppDbContext(options);

            // Seed test data
            _testDepartments = new List<Department>();
            for (int i = 0; i < 100; i++)
            {
                _testDepartments.Add(new Department
                {
                    DepartmentName = $"Department {i}"
                });
            }
            _context.Departments.AddRange(_testDepartments);
            _context.SaveChanges();

            // Create employees for performance testing
            _testEmployees = new List<Employee>();
            for (int i = 0; i < 1000; i++)
            {
                _testEmployees.Add(new Employee
                {
                    FirstName = $"FirstName{i}",
                    LastName = $"LastName{i}",
                    Email = $"employee{i}@test.com",
                    Gender = i % 2 == 0 ? "Male" : "Female",
                    Address = $"Address {i}",
                    DepartmentId = _testDepartments[i % 100].DepartmentId,
                    HireDate = DateTime.Now.AddDays(-i)
                });
            }
            _context.Employees.AddRange(_testEmployees);
            _context.SaveChanges();
        }

        [GlobalCleanup]
        public void Cleanup()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Benchmark]
        public async Task<List<Department>> GetAllDepartments()
        {
            return await _context.Departments.ToListAsync();
        }

        [Benchmark]
        public async Task<List<Employee>> GetAllEmployees()
        {
            return await _context.Employees.ToListAsync();
        }

        [Benchmark]
        public async Task<List<Employee>> GetEmployeesWithDepartment()
        {
            return await _context.Employees
                .Include(e => e.Department)
                .ToListAsync();
        }

        [Benchmark]
        public async Task<Employee> GetEmployeeById()
        {
            return await _context.Employees.FindAsync(_testEmployees[500].EmployeeId);
        }

        [Benchmark]
        public async Task<Department> CreateDepartment()
        {
            var dept = new Department
            {
                DepartmentName = "New Department"
            };
            _context.Departments.Add(dept);
            await _context.SaveChangesAsync();
            return dept;
        }

        [Benchmark]
        public async Task<Employee> CreateEmployee()
        {
            var employee = new Employee
            {
                FirstName = "New",
                LastName = "Employee",
                Email = $"new{Guid.NewGuid()}@test.com",
                Gender = "Male",
                Address = "New Address",
                DepartmentId = _testDepartments[0].DepartmentId,
                HireDate = DateTime.Now
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        [Benchmark]
        public async Task<List<Employee>> QueryEmployeesByDepartment()
        {
            return await _context.Employees
                .Where(e => e.DepartmentId == _testDepartments[0].DepartmentId)
                .ToListAsync();
        }

        [Benchmark]
        public async Task<int> CountEmployeesByGender()
        {
            return await _context.Employees
                .Where(e => e.Gender == "Male")
                .CountAsync();
        }

        [Benchmark]
        public async Task<List<Employee>> SearchEmployeesByName()
        {
            return await _context.Employees
                .Where(e => e.FirstName.Contains("FirstName1"))
                .ToListAsync();
        }
    }

    /// <summary>
    /// Performance tests for Leave operations
    /// </summary>
    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 2, iterationCount: 3)]
    public class LeavePerformanceBenchmarks
    {
        private AppDbContext _context;
        private List<Employee> _employees;
        private List<Leave> _leaves;

        [GlobalSetup]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "LeavesBenchmarkDb")
                .Options;
            
            _context = new AppDbContext(options);

            // Create departments and employees
            var dept = new Department { DepartmentName = "IT" };
            _context.Departments.Add(dept);
            _context.SaveChanges();

            _employees = new List<Employee>();
            for (int i = 0; i < 500; i++)
            {
                _employees.Add(new Employee
                {
                    FirstName = $"Emp{i}",
                    LastName = $"Last{i}",
                    Email = $"emp{i}@test.com",
                    Gender = "M",
                    Address = "Addr",
                    DepartmentId = dept.DepartmentId,
                    HireDate = DateTime.Now
                });
            }
            _context.Employees.AddRange(_employees);
            _context.SaveChanges();

            // Create leaves
            _leaves = new List<Leave>();
            foreach (var emp in _employees.Take(400))
            {
                _leaves.Add(new Leave
                {
                    EmployeeId = emp.EmployeeId,
                    LeaveType = "Vacation",
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(5),
                    Status = "Pending"
                });
            }
            _context.Leaves.AddRange(_leaves);
            _context.SaveChanges();
        }

        [GlobalCleanup]
        public void Cleanup()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Benchmark]
        public async Task<List<Leave>> GetAllLeaves()
        {
            return await _context.Leaves.ToListAsync();
        }

        [Benchmark]
        public async Task<List<Leave>> GetPendingLeaves()
        {
            return await _context.Leaves
                .Where(l => l.Status == "Pending")
                .ToListAsync();
        }

        [Benchmark]
        public async Task<List<Leave>> GetLeavesWithEmployee()
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .ToListAsync();
        }
    }

    /// <summary>
    /// Main entry point for running benchmarks
    /// </summary>
    public class BenchmarkRunnerHelper
    {
        public static void RunBenchmarks()
        {
            var dbSummary = BenchmarkDotNet.Running.BenchmarkRunner.Run<DatabasePerformanceBenchmarks>();
            var leaveSummary = BenchmarkDotNet.Running.BenchmarkRunner.Run<LeavePerformanceBenchmarks>();
        }
    }
}

/* 
 * Example Results Interpretation:
 * 
 * Method                         | Mean       | Error     | StdDev    | Gen0   | Allocated
 * ------------------------------ |-----------:|----------:|----------:|-------:|----------:
 * GetAllDepartments             |   1.234 ms |  0.023 ms |  0.021 ms |  1.25  |    12 KB
 * GetAllEmployees               |  15.678 ms |  0.312 ms |  0.289 ms | 12.50  |   120 KB
 * GetEmployeesWithDepartment    |  18.234 ms |  0.402 ms |  0.391 ms | 15.00  |   150 KB
 * 
 * Guidelines:
 * - Operations < 10ms: Excellent
 * - Operations 10-50ms: Good
 * - Operations 50-100ms: Acceptable
 * - Operations > 100ms: Needs optimization
 * 
 * To run these benchmarks:
 * 1. Build in Release mode: dotnet build -c Release
 * 2. Run benchmarks: dotnet run -c Release --project EmployeeWebbApi.IntegrationTests
 */
