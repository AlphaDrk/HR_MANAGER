using EmployeeWebbApi.Controllers;
using EmployeeWebbApi.Repositories;
using EmployeeWebbApi.Services;
using MesClasses.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FluentAssertions;
using Xunit;

namespace EmployeeWebbApi.UnitTests.Controllers
{
    public class EmployeeControllerTests
    {
        private readonly Mock<IEmployeeRepository> _mockRepo;
        private readonly Mock<IExportService> _mockExportService;
        private readonly EmployeeController _controller;

        public EmployeeControllerTests()
        {
            _mockRepo = new Mock<IEmployeeRepository>();
            _mockExportService = new Mock<IExportService>();
            _controller = new EmployeeController(_mockRepo.Object, _mockExportService.Object);
        }

        #region GetEmployees Tests

        [Fact]
        public async Task GetEmployees_ReturnsOkResult_WithListOfEmployees()
        {
            // Arrange
            var employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com" },
                new Employee { EmployeeId = 2, FirstName = "Jane", LastName = "Smith", Email = "jane@example.com" }
            };
            _mockRepo.Setup(repo => repo.GetEmployees())
                .ReturnsAsync(employees);

            // Act
            var result = await _controller.GetEmployees();

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedEmployees = okResult.Value.Should().BeAssignableTo<IEnumerable<Employee>>().Subject;
            returnedEmployees.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetEmployees_ReturnsEmptyList_WhenNoEmployees()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetEmployees())
                .ReturnsAsync(new List<Employee>());

            // Act
            var result = await _controller.GetEmployees();

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedEmployees = okResult.Value.Should().BeAssignableTo<IEnumerable<Employee>>().Subject;
            returnedEmployees.Should().BeEmpty();
        }

        [Fact]
        public async Task GetEmployees_Returns500_WhenExceptionThrown()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetEmployees())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetEmployees();

            // Assert
            var statusCodeResult = result.Should().BeOfType<ObjectResult>().Subject;
            statusCodeResult.StatusCode.Should().Be(500);
        }

        #endregion

        #region GetEmployee Tests

        [Fact]
        public async Task GetEmployee_ReturnsOkResult_WhenEmployeeExists()
        {
            // Arrange
            var employee = new Employee 
            { 
                EmployeeId = 1, 
                FirstName = "John", 
                LastName = "Doe",
                Email = "john@example.com",
                Gender = "Male",
                Address = "123 Main St"
            };
            _mockRepo.Setup(repo => repo.GetEmployee(1))
                .ReturnsAsync(employee);

            // Act
            var result = await _controller.GetEmployee(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedEmployee = okResult.Value.Should().BeAssignableTo<Employee>().Subject;
            returnedEmployee.EmployeeId.Should().Be(1);
            returnedEmployee.FirstName.Should().Be("John");
        }

        [Fact]
        public async Task GetEmployee_ReturnsNotFound_WhenEmployeeDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetEmployee(It.IsAny<int>()))
                .ReturnsAsync((Employee)null);

            // Act
            var result = await _controller.GetEmployee(999);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task GetEmployee_Returns500_WhenExceptionThrown()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetEmployee(It.IsAny<int>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetEmployee(1);

            // Assert
            var statusCodeResult = result.Result.Should().BeOfType<ObjectResult>().Subject;
            statusCodeResult.StatusCode.Should().Be(500);
        }

        #endregion

        #region CreateEmployee Tests

        [Fact]
        public async Task CreateEmployee_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            // Arrange
            var newEmployee = new Employee
            {
                FirstName = "Alice",
                LastName = "Johnson",
                Email = "alice@example.com",
                Gender = "Female",
                Address = "456 Oak St",
                DepartmentId = 1,
                HireDate = DateTime.Now
            };
            var createdEmployee = new Employee
            {
                EmployeeId = 3,
                FirstName = "Alice",
                LastName = "Johnson",
                Email = "alice@example.com",
                Gender = "Female",
                Address = "456 Oak St",
                DepartmentId = 1,
                HireDate = DateTime.Now
            };

            _mockRepo.Setup(repo => repo.GetEmployeeByEmail(It.IsAny<string>()))
                .ReturnsAsync((Employee)null);
            _mockRepo.Setup(repo => repo.AddEmployee(It.IsAny<Employee>()))
                .ReturnsAsync(createdEmployee);

            // Act
            var result = await _controller.CreateEmployee(newEmployee);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            createdResult.ActionName.Should().Be(nameof(_controller.GetEmployee));
            var returnedEmployee = createdResult.Value.Should().BeAssignableTo<Employee>().Subject;
            returnedEmployee.EmployeeId.Should().Be(3);
        }

        [Fact]
        public async Task CreateEmployee_ReturnsBadRequest_WhenEmployeeIsNull()
        {
            // Act
            var result = await _controller.CreateEmployee(null);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task CreateEmployee_ReturnsBadRequest_WhenFirstNameIsMissing()
        {
            // Arrange
            var newEmployee = new Employee
            {
                FirstName = "",
                LastName = "Johnson",
                Email = "alice@example.com",
                Gender = "Female",
                Address = "456 Oak St"
            };

            // Act
            var result = await _controller.CreateEmployee(newEmployee);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task CreateEmployee_ReturnsBadRequest_WhenFirstNameIsTooShort()
        {
            // Arrange
            var newEmployee = new Employee
            {
                FirstName = "A",
                LastName = "Johnson",
                Email = "alice@example.com",
                Gender = "Female",
                Address = "456 Oak St"
            };

            // Act
            var result = await _controller.CreateEmployee(newEmployee);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task CreateEmployee_ReturnsBadRequest_WhenEmailAlreadyExists()
        {
            // Arrange
            var existingEmployee = new Employee
            {
                EmployeeId = 1,
                Email = "alice@example.com"
            };
            var newEmployee = new Employee
            {
                FirstName = "Alice",
                LastName = "Johnson",
                Email = "alice@example.com",
                Gender = "Female",
                Address = "456 Oak St"
            };

            _mockRepo.Setup(repo => repo.GetEmployeeByEmail("alice@example.com"))
                .ReturnsAsync(existingEmployee);

            // Act
            var result = await _controller.CreateEmployee(newEmployee);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task CreateEmployee_SetsHireDate_WhenNotProvided()
        {
            // Arrange
            var newEmployee = new Employee
            {
                FirstName = "Alice",
                LastName = "Johnson",
                Email = "alice@example.com",
                Gender = "Female",
                Address = "456 Oak St",
                DepartmentId = 1
            };
            var createdEmployee = new Employee
            {
                EmployeeId = 3,
                FirstName = "Alice",
                LastName = "Johnson",
                Email = "alice@example.com",
                Gender = "Female",
                Address = "456 Oak St",
                DepartmentId = 1,
                HireDate = DateTime.Now
            };

            _mockRepo.Setup(repo => repo.GetEmployeeByEmail(It.IsAny<string>()))
                .ReturnsAsync((Employee)null);
            _mockRepo.Setup(repo => repo.AddEmployee(It.IsAny<Employee>()))
                .ReturnsAsync(createdEmployee);

            // Act
            var result = await _controller.CreateEmployee(newEmployee);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var returnedEmployee = createdResult.Value.Should().BeAssignableTo<Employee>().Subject;
            returnedEmployee.HireDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(5));
        }

        #endregion

        #region Validation Tests

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("   ")]
        public async Task CreateEmployee_ReturnsBadRequest_WhenRequiredFieldsAreEmpty(string emptyValue)
        {
            // Arrange
            var newEmployee = new Employee
            {
                FirstName = emptyValue,
                LastName = "Johnson",
                Email = "alice@example.com",
                Gender = "Female",
                Address = "456 Oak St"
            };

            // Act
            var result = await _controller.CreateEmployee(newEmployee);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Theory]
        [InlineData("Jo", "Johnson", "jo@example.com", "Male", "123 St")]
        [InlineData("Alice", "Do", "alice@example.com", "Female", "456 St")]
        public async Task CreateEmployee_ReturnsCreatedAtAction_WhenNamesAreMinimumLength(
            string firstName, string lastName, string email, string gender, string address)
        {
            // Arrange
            var newEmployee = new Employee
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Gender = gender,
                Address = address,
                DepartmentId = 1
            };
            var createdEmployee = new Employee
            {
                EmployeeId = 1,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Gender = gender,
                Address = address,
                DepartmentId = 1,
                HireDate = DateTime.Now
            };

            _mockRepo.Setup(repo => repo.GetEmployeeByEmail(It.IsAny<string>()))
                .ReturnsAsync((Employee)null);
            _mockRepo.Setup(repo => repo.AddEmployee(It.IsAny<Employee>()))
                .ReturnsAsync(createdEmployee);

            // Act
            var result = await _controller.CreateEmployee(newEmployee);

            // Assert
            result.Result.Should().BeOfType<CreatedAtActionResult>();
        }

        #endregion
    }
}
