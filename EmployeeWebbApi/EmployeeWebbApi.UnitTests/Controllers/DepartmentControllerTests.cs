using EmployeeWebbApi.Controllers;
using EmployeeWebbApi.Repositories;
using MesClasses.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FluentAssertions;
using Xunit;

namespace EmployeeWebbApi.UnitTests.Controllers
{
    public class DepartmentControllerTests
    {
        private readonly Mock<IDepartmentRepository> _mockRepo;
        private readonly DepartmentController _controller;

        public DepartmentControllerTests()
        {
            _mockRepo = new Mock<IDepartmentRepository>();
            _controller = new DepartmentController(_mockRepo.Object);
        }

        #region GetAllDepartments Tests

        [Fact]
        public async Task GetAllDepartments_ReturnsOkResult_WithListOfDepartments()
        {
            // Arrange
            var departments = new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" }
            };
            _mockRepo.Setup(repo => repo.GetAllDepartmentsAsync())
                .ReturnsAsync(departments);

            // Act
            var result = await _controller.GetAllDepartments();

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedDepartments = okResult.Value.Should().BeAssignableTo<IEnumerable<Department>>().Subject;
            returnedDepartments.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAllDepartments_ReturnsEmptyList_WhenNoDepartments()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetAllDepartmentsAsync())
                .ReturnsAsync(new List<Department>());

            // Act
            var result = await _controller.GetAllDepartments();

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedDepartments = okResult.Value.Should().BeAssignableTo<IEnumerable<Department>>().Subject;
            returnedDepartments.Should().BeEmpty();
        }

        #endregion

        #region GetDepartment Tests

        [Fact]
        public async Task GetDepartment_ReturnsOkResult_WhenDepartmentExists()
        {
            // Arrange
            var department = new Department { DepartmentId = 1, DepartmentName = "IT" };
            _mockRepo.Setup(repo => repo.GetDepartmentByIdAsync(1))
                .ReturnsAsync(department);

            // Act
            var result = await _controller.GetDepartment(1);

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedDepartment = okResult.Value.Should().BeAssignableTo<Department>().Subject;
            returnedDepartment.DepartmentId.Should().Be(1);
            returnedDepartment.DepartmentName.Should().Be("IT");
        }

        [Fact]
        public async Task GetDepartment_ReturnsNotFound_WhenDepartmentDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetDepartmentByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Department)null);

            // Act
            var result = await _controller.GetDepartment(999);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion

        #region CreateDepartment Tests

        [Fact]
        public async Task CreateDepartment_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            // Arrange
            var newDepartment = new Department { DepartmentName = "Finance" };
            var createdDepartment = new Department { DepartmentId = 3, DepartmentName = "Finance" };
            
            _mockRepo.Setup(repo => repo.GetAllDepartmentsAsync())
                .ReturnsAsync(new List<Department>());
            _mockRepo.Setup(repo => repo.CreateDepartmentAsync(It.IsAny<Department>()))
                .ReturnsAsync(createdDepartment);

            // Act
            var result = await _controller.CreateDepartment(newDepartment);

            // Assert
            var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
            createdResult.ActionName.Should().Be(nameof(_controller.GetDepartment));
            var returnedDepartment = createdResult.Value.Should().BeAssignableTo<Department>().Subject;
            returnedDepartment.DepartmentId.Should().Be(3);
        }

        [Fact]
        public async Task CreateDepartment_ReturnsBadRequest_WhenDuplicateName()
        {
            // Arrange
            var existing = new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            };
            var newDepartment = new Department { DepartmentName = "IT" };
            
            _mockRepo.Setup(repo => repo.GetAllDepartmentsAsync())
                .ReturnsAsync(existing);

            // Act
            var result = await _controller.CreateDepartment(newDepartment);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task CreateDepartment_ReturnsBadRequest_WhenModelStateInvalid()
        {
            // Arrange
            var newDepartment = new Department { DepartmentName = "" };
            _controller.ModelState.AddModelError("DepartmentName", "Required");

            // Act
            var result = await _controller.CreateDepartment(newDepartment);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region UpdateDepartment Tests

        [Fact]
        public async Task UpdateDepartment_ReturnsOkResult_WhenUpdateSucceeds()
        {
            // Arrange
            var updatedDepartment = new Department { DepartmentId = 1, DepartmentName = "IT Updated" };
            
            _mockRepo.Setup(repo => repo.GetAllDepartmentsAsync())
                .ReturnsAsync(new List<Department>());
            _mockRepo.Setup(repo => repo.UpdateDepartmentAsync(1, It.IsAny<Department>()))
                .ReturnsAsync(updatedDepartment);

            // Act
            var result = await _controller.UpdateDepartment(1, updatedDepartment);

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedDepartment = okResult.Value.Should().BeAssignableTo<Department>().Subject;
            returnedDepartment.DepartmentName.Should().Be("IT Updated");
        }

        [Fact]
        public async Task UpdateDepartment_ReturnsNotFound_WhenDepartmentDoesNotExist()
        {
            // Arrange
            var department = new Department { DepartmentId = 999, DepartmentName = "Nonexistent" };
            
            _mockRepo.Setup(repo => repo.GetAllDepartmentsAsync())
                .ReturnsAsync(new List<Department>());
            _mockRepo.Setup(repo => repo.UpdateDepartmentAsync(999, It.IsAny<Department>()))
                .ReturnsAsync((Department)null);

            // Act
            var result = await _controller.UpdateDepartment(999, department);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task UpdateDepartment_ReturnsBadRequest_WhenDuplicateName()
        {
            // Arrange
            var existing = new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" }
            };
            var updatedDepartment = new Department { DepartmentId = 1, DepartmentName = "HR" };
            
            _mockRepo.Setup(repo => repo.GetAllDepartmentsAsync())
                .ReturnsAsync(existing);

            // Act
            var result = await _controller.UpdateDepartment(1, updatedDepartment);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region DeleteDepartment Tests

        [Fact]
        public async Task DeleteDepartment_ReturnsNoContent_WhenDeleteSucceeds()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.DeleteDepartmentAsync(1))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.DeleteDepartment(1);

            // Assert
            result.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public async Task DeleteDepartment_ReturnsNotFound_WhenDepartmentDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.DeleteDepartmentAsync(999))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.DeleteDepartment(999);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion
    }
}
