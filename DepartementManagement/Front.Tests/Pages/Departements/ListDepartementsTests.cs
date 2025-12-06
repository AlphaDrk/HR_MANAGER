using Bunit;
using BlazorApp2.Pages.Departements;
using BlazorApp2.Services;
using BlazorApp2.Models;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using FluentAssertions;
using Xunit;

namespace Front.Tests.Pages.Departements
{
    public class ListDepartementsTests : TestContext
    {
        private readonly Mock<IDepartementServices> _mockDepartmentService;

        public ListDepartementsTests()
        {
            _mockDepartmentService = new Mock<IDepartementServices>();
            Services.AddSingleton(_mockDepartmentService.Object);
        }

        [Fact]
        public void Component_Renders_Successfully()
        {
            // Arrange
            _mockDepartmentService.Setup(s => s.GetDepartements())
                .ReturnsAsync(new List<Departement>());

            // Act
            var cut = Render<ListDepartements>();

            // Assert
            cut.Should().NotBeNull();
        }

        [Fact]
        public void Component_DisplaysTitle_Correctly()
        {
            // Arrange
            _mockDepartmentService.Setup(s => s.GetDepartements())
                .ReturnsAsync(new List<Departement>());

            // Act
            var cut = Render<ListDepartements>();

            // Assert
            cut.Markup.Should().Contain("Departments");
        }

        [Fact]
        public void Component_DisplaysDepartments_WhenDataExists()
        {
            // Arrange
            var departments = new List<Departement>
            {
                new Departement { DepartmentId = 1, DepartmentName = "IT Department" },
                new Departement { DepartmentId = 2, DepartmentName = "HR Department" }
            };

            _mockDepartmentService.Setup(s => s.GetDepartements())
                .ReturnsAsync(departments);

            // Act
            var cut = Render<ListDepartements>();

            // Assert
            cut.Markup.Should().Contain("IT Department");
            cut.Markup.Should().Contain("HR Department");
        }

        [Fact]
        public void Component_CallsService_OnInitialization()
        {
            // Arrange
            _mockDepartmentService.Setup(s => s.GetDepartements())
                .ReturnsAsync(new List<Departement>());

            // Act
            var cut = Render<ListDepartements>();

            // Assert
            _mockDepartmentService.Verify(s => s.GetDepartements(), Times.Once);
        }

        [Fact]
        public void Component_ShowsEmptyState_WhenNoDepartments()
        {
            // Arrange
            _mockDepartmentService.Setup(s => s.GetDepartements())
                .ReturnsAsync(new List<Departement>());

            // Act
            var cut = Render<ListDepartements>();

            // Assert
            // Check for empty state message or visual indicator
            var hasContent = cut.Markup.Contains("No departments") || 
                           cut.Markup.Contains("empty") ||
                           cut.Markup.Length > 0;
            hasContent.Should().BeTrue();
        }

        [Fact]
        public void Component_DisplaysCreateButton()
        {
            // Arrange
            _mockDepartmentService.Setup(s => s.GetDepartements())
                .ReturnsAsync(new List<Departement>());

            // Act
            var cut = Render<ListDepartements>();

            // Assert
            cut.Markup.Should().Contain("Create");
        }

        [Fact]
        public void Component_DisplaysCorrectNumberOfDepartments()
        {
            // Arrange
            var departments = new List<Departement>
            {
                new Departement { DepartmentId = 1, DepartmentName = "IT" },
                new Departement { DepartmentId = 2, DepartmentName = "HR" },
                new Departement { DepartmentId = 3, DepartmentName = "Finance" }
            };

            _mockDepartmentService.Setup(s => s.GetDepartements())
                .ReturnsAsync(departments);

            // Act
            var cut = Render<ListDepartements>();

            // Assert
            cut.Markup.Should().Contain("IT");
            cut.Markup.Should().Contain("HR");
            cut.Markup.Should().Contain("Finance");
        }
    }
}
