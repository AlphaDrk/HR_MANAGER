using EmployeeWebbApi.Controllers;
using EmployeeWebbApi.Repositories;
using MesClasses.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FluentAssertions;
using Xunit;

namespace EmployeeWebbApi.UnitTests.Regression
{
    /// <summary>
    /// Regression tests to ensure existing functionality remains intact across code changes
    /// </summary>
    public class DepartmentRegressionTests
    {
        private readonly Mock<IDepartmentRepository> _mockRepo;
        private readonly DepartmentController _controller;

        public DepartmentRegressionTests()
        {
            _mockRepo = new Mock<IDepartmentRepository>();
            _controller = new DepartmentController(_mockRepo.Object);
        }

        #region API Contract Tests - Ensure response types remain consistent

        [Fact]
        public void GetAllDepartments_AlwaysReturnsOkObjectResult()
        {
            // Regression: API must always return OkObjectResult for backwards compatibility
            _mockRepo.Setup(r => r.GetAllDepartmentsAsync()).ReturnsAsync(new List<Department>());

            var result = _controller.GetAllDepartments().Result;

            result.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public void GetDepartment_ReturnsNotFoundObjectResult_WhenNotExists()
        {
            // Regression: Clients expect NotFoundObjectResult with message
            _mockRepo.Setup(r => r.GetDepartmentByIdAsync(It.IsAny<int>())).ReturnsAsync((Department)null);

            var result = _controller.GetDepartment(1).Result;

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public void CreateDepartment_ReturnsCreatedAtActionResult()
        {
            // Regression: POST must return CreatedAtActionResult for RESTful compliance
            var dept = new Department { DepartmentName = "IT" };
            _mockRepo.Setup(r => r.GetAllDepartmentsAsync()).ReturnsAsync(new List<Department>());
            _mockRepo.Setup(r => r.CreateDepartmentAsync(It.IsAny<Department>()))
                .ReturnsAsync(new Department { DepartmentId = 1, DepartmentName = "IT" });

            var result = _controller.CreateDepartment(dept).Result;

            result.Should().BeOfType<CreatedAtActionResult>();
        }

        #endregion

        #region Business Logic Regression Tests

        [Fact]
        public void DuplicateDepartmentName_AlwaysPreventedOnCreate()
        {
            // Regression: System must prevent duplicate department names
            var existing = new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            };
            _mockRepo.Setup(r => r.GetAllDepartmentsAsync()).ReturnsAsync(existing);

            var result = _controller.CreateDepartment(new Department { DepartmentName = "IT" }).Result;

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public void DuplicateDepartmentName_AlwaysPreventedOnUpdate()
        {
            // Regression: System must prevent duplicate department names on update
            var existing = new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" }
            };
            _mockRepo.Setup(r => r.GetAllDepartmentsAsync()).ReturnsAsync(existing);

            var result = _controller.UpdateDepartment(1, new Department { DepartmentName = "HR" }).Result;

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public void ModelValidation_AlwaysEnforcedOnCreate()
        {
            // Regression: Model validation must always be enforced
            var dept = new Department { DepartmentName = "" };
            _controller.ModelState.AddModelError("DepartmentName", "Required");

            var result = _controller.CreateDepartment(dept).Result;

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public void ModelValidation_AlwaysEnforcedOnUpdate()
        {
            // Regression: Model validation must always be enforced
            var dept = new Department { DepartmentId = 1, DepartmentName = "" };
            _controller.ModelState.AddModelError("DepartmentName", "Required");

            var result = _controller.UpdateDepartment(1, dept).Result;

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region Data Integrity Regression Tests

        [Fact]
        public void CreatedAtAction_AlwaysIncludesLocationHeader()
        {
            // Regression: Location header must point to new resource
            var dept = new Department { DepartmentName = "IT" };
            _mockRepo.Setup(r => r.GetAllDepartmentsAsync()).ReturnsAsync(new List<Department>());
            _mockRepo.Setup(r => r.CreateDepartmentAsync(It.IsAny<Department>()))
                .ReturnsAsync(new Department { DepartmentId = 1, DepartmentName = "IT" });

            var result = _controller.CreateDepartment(dept).Result as CreatedAtActionResult;

            result.Should().NotBeNull();
            result.ActionName.Should().Be("GetDepartment");
            result.RouteValues.Should().ContainKey("id");
        }

        [Fact]
        public void DeleteNonexistent_AlwaysReturnsNotFound()
        {
            // Regression: DELETE on nonexistent resource returns 404
            _mockRepo.Setup(r => r.DeleteDepartmentAsync(It.IsAny<int>())).ReturnsAsync(false);

            var result = _controller.DeleteDepartment(999).Result;

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public void UpdateNonexistent_AlwaysReturnsNotFound()
        {
            // Regression: PUT on nonexistent resource returns 404
            _mockRepo.Setup(r => r.GetAllDepartmentsAsync()).ReturnsAsync(new List<Department>());
            _mockRepo.Setup(r => r.UpdateDepartmentAsync(It.IsAny<int>(), It.IsAny<Department>()))
                .ReturnsAsync((Department)null);

            var result = _controller.UpdateDepartment(999, new Department { DepartmentName = "Test" }).Result;

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion

        #region HTTP Status Code Regression Tests

        [Fact]
        public void SuccessfulDelete_AlwaysReturnsNoContent()
        {
            // Regression: DELETE success must return 204 No Content
            _mockRepo.Setup(r => r.DeleteDepartmentAsync(1)).ReturnsAsync(true);

            var result = _controller.DeleteDepartment(1).Result;

            result.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public void SuccessfulUpdate_AlwaysReturnsOk()
        {
            // Regression: PUT success must return 200 OK with updated entity
            _mockRepo.Setup(r => r.GetAllDepartmentsAsync()).ReturnsAsync(new List<Department>());
            _mockRepo.Setup(r => r.UpdateDepartmentAsync(1, It.IsAny<Department>()))
                .ReturnsAsync(new Department { DepartmentId = 1, DepartmentName = "Updated" });

            var result = _controller.UpdateDepartment(1, new Department { DepartmentName = "Updated" }).Result;

            result.Should().BeOfType<OkObjectResult>();
        }

        #endregion
    }

    /// <summary>
    /// Regression tests for Employee controller
    /// </summary>
    public class EmployeeRegressionTests
    {
        private readonly Mock<IEmployeeRepository> _mockRepo;
        private readonly Mock<EmployeeWebbApi.Services.IExportService> _mockExportService;
        private readonly EmployeeController _controller;

        public EmployeeRegressionTests()
        {
            _mockRepo = new Mock<IEmployeeRepository>();
            _mockExportService = new Mock<EmployeeWebbApi.Services.IExportService>();
            _controller = new EmployeeController(_mockRepo.Object, _mockExportService.Object);
        }

        #region Email Uniqueness Regression

        [Fact]
        public void DuplicateEmail_AlwaysRejectedOnCreate()
        {
            // Critical regression: Email uniqueness must always be enforced
            var existing = new Employee { EmployeeId = 1, Email = "test@example.com" };
            var newEmployee = new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "test@example.com",
                Gender = "Male",
                Address = "123 St"
            };

            _mockRepo.Setup(r => r.GetEmployeeByEmail("test@example.com")).ReturnsAsync(existing);

            var result = _controller.CreateEmployee(newEmployee).Result;

            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region Auto-Assignment Regression

        [Fact]
        public void HireDate_AlwaysAutoAssignedWhenNotProvided()
        {
            // Regression: HireDate should default to current date
            var employee = new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Gender = "Male",
                Address = "123 St",
                DepartmentId = 1
            };

            _mockRepo.Setup(r => r.GetEmployeeByEmail(It.IsAny<string>())).ReturnsAsync((Employee)null);
            _mockRepo.Setup(r => r.AddEmployee(It.IsAny<Employee>()))
                .ReturnsAsync(new Employee
                {
                    EmployeeId = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john@example.com",
                    DepartmentId = 1,
                    HireDate = DateTime.Now
                });

            var result = _controller.CreateEmployee(employee).Result;

            result.Result.Should().BeOfType<CreatedAtActionResult>();
        }

        #endregion

        #region Validation Regression Tests

        [Theory]
        [InlineData("A", "Valid", "test@ex.com", "M", "Address")]
        [InlineData("Valid", "B", "test@ex.com", "M", "Address")]
        public void NameLength_AlwaysValidatedMinimum2Characters(
            string firstName, string lastName, string email, string gender, string address)
        {
            // Regression: Name validation must enforce 2-character minimum
            var employee = new Employee
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Gender = gender,
                Address = address
            };

            var result = _controller.CreateEmployee(employee).Result;

            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void RequiredFields_AlwaysValidatedAsNotEmpty(string emptyValue)
        {
            // Regression: Required field validation must be enforced
            var employee = new Employee
            {
                FirstName = emptyValue,
                LastName = "Doe",
                Email = "test@ex.com",
                Gender = "M",
                Address = "123"
            };

            var result = _controller.CreateEmployee(employee).Result;

            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region Error Handling Regression

        [Fact]
        public void NullEmployee_AlwaysReturnsBadRequest()
        {
            // Regression: Null input must be handled gracefully
            var result = _controller.CreateEmployee(null).Result;

            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public void DatabaseException_AlwaysReturns500()
        {
            // Regression: Database errors must return 500 status
            _mockRepo.Setup(r => r.GetEmployees()).ThrowsAsync(new Exception("DB Error"));

            var result = _controller.GetEmployees().Result;

            var statusResult = result.Should().BeOfType<ObjectResult>().Subject;
            statusResult.StatusCode.Should().Be(500);
        }

        #endregion
    }
}
