using EmployeeWebbApi.Data;
using MesClasses.Models;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;

namespace EmployeeWebbApi.IntegrationTests.Data
{
    public class AppDbContextIntegrationTests : IDisposable
    {
        private readonly AppDbContext _context;

        public AppDbContextIntegrationTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            _context = new AppDbContext(options);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        #region Department Integration Tests

        [Fact]
        public async Task CanAddDepartment_ToDatabase()
        {
            // Arrange
            var department = new Department 
            { 
                DepartmentName = "IT Department"
            };

            // Act
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            // Assert
            var savedDepartment = await _context.Departments.FirstOrDefaultAsync();
            savedDepartment.Should().NotBeNull();
            savedDepartment.DepartmentName.Should().Be("IT Department");
            savedDepartment.DepartmentId.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task CanRetrieveDepartment_ById()
        {
            // Arrange
            var department = new Department { DepartmentName = "HR" };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            // Act
            var retrieved = await _context.Departments.FindAsync(department.DepartmentId);

            // Assert
            retrieved.Should().NotBeNull();
            retrieved.DepartmentName.Should().Be("HR");
        }

        [Fact]
        public async Task CanUpdateDepartment_InDatabase()
        {
            // Arrange
            var department = new Department { DepartmentName = "Sales" };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            // Act
            department.DepartmentName = "Sales & Marketing";
            await _context.SaveChangesAsync();

            // Assert
            var updated = await _context.Departments.FindAsync(department.DepartmentId);
            updated.DepartmentName.Should().Be("Sales & Marketing");
        }

        [Fact]
        public async Task CanDeleteDepartment_FromDatabase()
        {
            // Arrange
            var department = new Department { DepartmentName = "Finance" };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            var departmentId = department.DepartmentId;

            // Act
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            // Assert
            var deleted = await _context.Departments.FindAsync(departmentId);
            deleted.Should().BeNull();
        }

        #endregion

        #region Employee Integration Tests

        [Fact]
        public async Task CanAddEmployee_WithDepartment()
        {
            // Arrange
            var department = new Department { DepartmentName = "IT" };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var employee = new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Gender = "Male",
                Address = "123 Main St",
                HireDate = DateTime.Now,
                DepartmentId = department.DepartmentId
            };

            // Act
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Assert
            var savedEmployee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync();
            
            savedEmployee.Should().NotBeNull();
            savedEmployee.FirstName.Should().Be("John");
            savedEmployee.Department.Should().NotBeNull();
            savedEmployee.Department.DepartmentName.Should().Be("IT");
        }

        [Fact]
        public async Task CanQueryEmployees_ByDepartment()
        {
            // Arrange
            var itDept = new Department { DepartmentName = "IT" };
            var hrDept = new Department { DepartmentName = "HR" };
            _context.Departments.AddRange(itDept, hrDept);
            await _context.SaveChangesAsync();

            _context.Employees.AddRange(
                new Employee { FirstName = "Alice", LastName = "Smith", Email = "alice@ex.com", Gender = "F", Address = "123", DepartmentId = itDept.DepartmentId, HireDate = DateTime.Now },
                new Employee { FirstName = "Bob", LastName = "Jones", Email = "bob@ex.com", Gender = "M", Address = "456", DepartmentId = itDept.DepartmentId, HireDate = DateTime.Now },
                new Employee { FirstName = "Carol", LastName = "White", Email = "carol@ex.com", Gender = "F", Address = "789", DepartmentId = hrDept.DepartmentId, HireDate = DateTime.Now }
            );
            await _context.SaveChangesAsync();

            // Act
            var itEmployees = await _context.Employees
                .Where(e => e.DepartmentId == itDept.DepartmentId)
                .ToListAsync();

            // Assert
            itEmployees.Should().HaveCount(2);
            itEmployees.All(e => e.DepartmentId == itDept.DepartmentId).Should().BeTrue();
        }

        [Fact]
        public async Task CanDeleteDepartment_CascadeDeletesEmployees()
        {
            // Arrange
            var department = new Department { DepartmentName = "Temp Dept" };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var employee = new Employee
            {
                FirstName = "Temp",
                LastName = "Employee",
                Email = "temp@ex.com",
                Gender = "M",
                Address = "Temp Address",
                DepartmentId = department.DepartmentId,
                HireDate = DateTime.Now
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var employeeId = employee.EmployeeId;

            // Act
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            // Assert
            var deletedEmployee = await _context.Employees.FindAsync(employeeId);
            deletedEmployee.Should().BeNull();
        }

        #endregion

        #region Contract Integration Tests

        [Fact]
        public async Task CanAddContract_ForEmployee()
        {
            // Arrange
            var department = new Department { DepartmentName = "IT" };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var employee = new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@ex.com",
                Gender = "M",
                Address = "123",
                DepartmentId = department.DepartmentId,
                HireDate = DateTime.Now
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var contract = new Contract
            {
                EmployeeId = employee.EmployeeId,
                ContractType = "Full-time",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddYears(1),
                Salary = 75000
            };

            // Act
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            // Assert
            var savedContract = await _context.Contracts
                .Include(c => c.Employee)
                .FirstOrDefaultAsync();
            
            savedContract.Should().NotBeNull();
            savedContract.Salary.Should().Be(75000);
            savedContract.Employee.FirstName.Should().Be("John");
        }

        #endregion

        #region Leave Integration Tests

        [Fact]
        public async Task CanAddLeave_ForEmployee()
        {
            // Arrange
            var department = new Department { DepartmentName = "IT" };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var employee = new Employee
            {
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane@ex.com",
                Gender = "F",
                Address = "456",
                DepartmentId = department.DepartmentId,
                HireDate = DateTime.Now
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var leave = new Leave
            {
                EmployeeId = employee.EmployeeId,
                LeaveType = "Vacation",
                StartDate = DateTime.Now.AddDays(7),
                EndDate = DateTime.Now.AddDays(14),
                Reason = "Family vacation",
                Status = "Pending"
            };

            // Act
            _context.Leaves.Add(leave);
            await _context.SaveChangesAsync();

            // Assert
            var savedLeave = await _context.Leaves
                .Include(l => l.Employee)
                .FirstOrDefaultAsync();
            
            savedLeave.Should().NotBeNull();
            savedLeave.LeaveType.Should().Be("Vacation");
            savedLeave.Status.Should().Be("Pending");
            savedLeave.Employee.FirstName.Should().Be("Jane");
        }

        [Fact]
        public async Task CanQueryLeaves_ByStatus()
        {
            // Arrange
            var department = new Department { DepartmentName = "IT" };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var employee = new Employee
            {
                FirstName = "Test",
                LastName = "User",
                Email = "test@ex.com",
                Gender = "M",
                Address = "789",
                DepartmentId = department.DepartmentId,
                HireDate = DateTime.Now
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            _context.Leaves.AddRange(
                new Leave { EmployeeId = employee.EmployeeId, LeaveType = "Sick", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(3), Status = "Approved" },
                new Leave { EmployeeId = employee.EmployeeId, LeaveType = "Vacation", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(5), Status = "Pending" },
                new Leave { EmployeeId = employee.EmployeeId, LeaveType = "Personal", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(2), Status = "Pending" }
            );
            await _context.SaveChangesAsync();

            // Act
            var pendingLeaves = await _context.Leaves
                .Where(l => l.Status == "Pending")
                .ToListAsync();

            // Assert
            pendingLeaves.Should().HaveCount(2);
            pendingLeaves.All(l => l.Status == "Pending").Should().BeTrue();
        }

        #endregion

        #region Training Integration Tests

        [Fact]
        public async Task CanAddTraining_WithParticipants()
        {
            // Arrange
            var department = new Department { DepartmentName = "IT" };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var employee1 = new Employee
            {
                FirstName = "Alice",
                LastName = "Johnson",
                Email = "alice@ex.com",
                Gender = "F",
                Address = "111",
                DepartmentId = department.DepartmentId,
                HireDate = DateTime.Now
            };
            var employee2 = new Employee
            {
                FirstName = "Bob",
                LastName = "Williams",
                Email = "bob@ex.com",
                Gender = "M",
                Address = "222",
                DepartmentId = department.DepartmentId,
                HireDate = DateTime.Now
            };
            _context.Employees.AddRange(employee1, employee2);
            await _context.SaveChangesAsync();

            var training = new Training
            {
                Title = "Security Awareness",
                Description = "Annual security training",
                StartDate = DateTime.Now.AddDays(30),
                EndDate = DateTime.Now.AddDays(31),
                Trainer = "John Security"
            };
            _context.Trainings.Add(training);
            await _context.SaveChangesAsync();

            _context.TrainingParticipants.AddRange(
                new TrainingParticipant { EmployeeId = employee1.EmployeeId, TrainingId = training.TrainingId },
                new TrainingParticipant { EmployeeId = employee2.EmployeeId, TrainingId = training.TrainingId }
            );
            await _context.SaveChangesAsync();

            // Act
            var savedTraining = await _context.Trainings
                .Include(t => t.Participants)
                .ThenInclude(p => p.Employee)
                .FirstOrDefaultAsync();

            // Assert
            savedTraining.Should().NotBeNull();
            savedTraining.Title.Should().Be("Security Awareness");
            savedTraining.Participants.Should().HaveCount(2);
        }

        #endregion

        #region Performance Evaluation Integration Tests

        [Fact]
        public async Task CanAddPerformanceEvaluation_ForEmployee()
        {
            // Arrange
            var department = new Department { DepartmentName = "Sales" };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var employee = new Employee
            {
                FirstName = "Michael",
                LastName = "Scott",
                Email = "michael@ex.com",
                Gender = "M",
                Address = "Scranton",
                DepartmentId = department.DepartmentId,
                HireDate = DateTime.Now.AddYears(-5)
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var evaluation = new PerformanceEvaluation
            {
                EmployeeId = employee.EmployeeId,
                EvaluationDate = DateTime.Now,
                EvaluationPeriod = "2025-Q1",
                PerformanceRating = 4,
                Objectives = "Meet quarterly targets",
                EvaluatorComments = "Excellent performance",
                Status = "Completed"
            };

            // Act
            _context.PerformanceEvaluations.Add(evaluation);
            await _context.SaveChangesAsync();

            // Assert
            var savedEvaluation = await _context.PerformanceEvaluations
                .Include(e => e.Employee)
                .FirstOrDefaultAsync();
            
            savedEvaluation.Should().NotBeNull();
            savedEvaluation.PerformanceRating.Should().Be(4);
            savedEvaluation.Employee.FirstName.Should().Be("Michael");
        }

        #endregion
    }
}
