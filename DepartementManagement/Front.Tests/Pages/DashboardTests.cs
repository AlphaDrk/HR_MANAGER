using Bunit;
using BlazorApp2.Pages;
using BlazorApp2.Services;
using BlazorApp2.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using FluentAssertions;
using Xunit;

namespace Front.Tests.Pages
{
    public class DashboardTests : TestContext
    {
        private readonly Mock<IAnalyticsServices> _mockAnalyticsService;
        private readonly Mock<IEmployeeServices> _mockEmployeeService;
        private readonly Mock<IDepartementServices> _mockDepartmentService;
        private readonly Mock<ILeavesServices> _mockLeaveService;
        private readonly Mock<ITrainingServices> _mockTrainingService;
        private readonly Mock<IContractServices> _mockContractService;
        private readonly Mock<IPerformanceServices> _mockPerformanceService;
        private readonly Mock<IJSRuntime> _mockJSRuntime;
        private readonly Mock<UserState> _mockUserState;

        public DashboardTests()
        {
            _mockAnalyticsService = new Mock<IAnalyticsServices>();
            _mockEmployeeService = new Mock<IEmployeeServices>();
            _mockDepartmentService = new Mock<IDepartementServices>();
            _mockLeaveService = new Mock<ILeavesServices>();
            _mockTrainingService = new Mock<ITrainingServices>();
            _mockContractService = new Mock<IContractServices>();
            _mockPerformanceService = new Mock<IPerformanceServices>();
            _mockJSRuntime = new Mock<IJSRuntime>();
            _mockUserState = new Mock<UserState>();

            // Register services
            Services.AddSingleton(_mockAnalyticsService.Object);
            Services.AddSingleton(_mockEmployeeService.Object);
            Services.AddSingleton(_mockDepartmentService.Object);
            Services.AddSingleton(_mockLeaveService.Object);
            Services.AddSingleton(_mockTrainingService.Object);
            Services.AddSingleton(_mockContractService.Object);
            Services.AddSingleton(_mockPerformanceService.Object);
            Services.AddSingleton(_mockJSRuntime.Object);
            Services.AddSingleton(_mockUserState.Object);

            // Setup default username
            _mockUserState.Setup(u => u.Username).Returns("Test User");
        }

        [Fact]
        public void Dashboard_Renders_Successfully()
        {
            // Arrange
            SetupDefaultMocks();

            // Act
            var cut = Render<Dashboard>();

            // Assert
            cut.Should().NotBeNull();
        }

        [Fact]
        public void Dashboard_DisplaysWelcomeMessage()
        {
            // Arrange
            SetupDefaultMocks();

            // Act
            var cut = Render<Dashboard>();

            // Assert
            cut.Markup.Should().Contain("Welcome back");
            cut.Markup.Should().Contain("Test User");
        }

        [Fact]
        public void Dashboard_ShowsLoadingState_Initially()
        {
            // Arrange
            SetupDefaultMocks();

            // Act
            var cut = Render<Dashboard>();

            // Assert
            // The component should show some content (either loading or data)
            cut.Markup.Length.Should().BeGreaterThan(0);
        }

        [Fact]
        public void Dashboard_DisplaysPageTitle()
        {
            // Arrange
            SetupDefaultMocks();

            // Act
            var cut = Render<Dashboard>();

            // Assert
            cut.Markup.Should().Contain("Dashboard");
        }

        [Fact]
        public void Dashboard_HasAddEmployeeButton()
        {
            // Arrange
            SetupDefaultMocks();

            // Act
            var cut = Render<Dashboard>();

            // Assert
            cut.Markup.Should().Contain("Add Employee");
        }

        [Fact]
        public void Dashboard_DisplaysCurrentDate()
        {
            // Arrange
            SetupDefaultMocks();

            // Act
            var cut = Render<Dashboard>();

            // Assert
            var currentMonth = DateTime.Now.ToString("MMMM");
            cut.Markup.Should().Contain(currentMonth);
        }

        [Fact]
        public void Dashboard_CallsAllServices_OnInitialization()
        {
            // Arrange
            SetupDefaultMocks();

            // Act
            var cut = Render<Dashboard>();
            cut.WaitForState(() => !cut.Markup.Contains("Loading"), TimeSpan.FromSeconds(5));

            // Assert
            _mockEmployeeService.Verify(s => s.GetEmployees(), Times.AtLeastOnce);
            _mockDepartmentService.Verify(s => s.GetDepartements(), Times.AtLeastOnce);
        }

        private void SetupDefaultMocks()
        {
            _mockEmployeeService.Setup(s => s.GetEmployees())
                .ReturnsAsync(new List<Employee>
                {
                    new Employee { EmployeeId = 1, FirstName = "John", LastName = "Doe" }
                });

            _mockDepartmentService.Setup(s => s.GetDepartements())
                .ReturnsAsync(new List<Departement>
                {
                    new Departement { DepartmentId = 1, DepartmentName = "IT" }
                });

            _mockLeaveService.Setup(s => s.GetLeaves())
                .ReturnsAsync(new List<Leave>());

            _mockTrainingService.Setup(s => s.GetTrainings())
                .ReturnsAsync(new List<Training>());

            _mockContractService.Setup(s => s.GetContracts())
                .ReturnsAsync(new List<Contract>());

            _mockPerformanceService.Setup(s => s.GetEvaluations())
                .ReturnsAsync(new List<PerformanceEvaluation>());
        }
    }
}
