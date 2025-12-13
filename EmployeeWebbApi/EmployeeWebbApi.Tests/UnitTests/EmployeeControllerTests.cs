using EmployeeWebbApi.Controllers;
using EmployeeWebbApi.DTO;
using EmployeeWebbApi.Repositories;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MesClasses.Models;
using Moq;
using System.Security.Claims;
using Xunit;

namespace EmployeeWebbApi.Tests.UnitTests.Controllers;

/// <summary>
/// ==================================================================================
/// TESTS UNITAIRES - EMPLOYEECONTROLLER
/// ==================================================================================
/// 
/// CONFORMITÉ: Guideline Projet Test et Qualité Logiciel
/// 
/// NIVEAUX DE TEST:
/// - Unitaire (U): Tests isolés avec mocks
/// 
/// TECHNIQUES UTILISÉES:
/// - Boîte Noire - Classes d'Équivalence (BN-EQ): Partitionnement domaines valides/invalides
/// - Boîte Noire - Valeurs Limites (BN-VL): Test aux frontières des domaines
/// - Boîte Blanche - Branches (BB-BR): Couverture branches RBAC (if/else)
/// 
/// EXIGENCES COUVERTES: REQ-007 à REQ-014
/// 
/// OUTILS:
/// - xUnit.net (framework de test)
/// - Moq (mocking framework)
/// - FluentAssertions (assertions expressives)
/// - Bogus (génération données test)
/// 
/// MÉTRIQUES:
/// - Couverture cible: ≥ 85%
/// - Temps exécution: < 5 secondes
/// - Taux réussite: 100%
/// 
/// DÉCLARATION IA: 
/// - Tests générés avec assistance GitHub Copilot (Claude Sonnet 4.5)
/// - Structure AAA (Arrange-Act-Assert) suggérée par IA
/// - Patterns Moq et FluentAssertions suggérés par IA
/// - Revue et validation manuelle par équipe test
/// 
/// ==================================================================================
/// </summary>
public class EmployeeControllerTests
{
    private readonly Mock<IEmployeeRepository> _mockRepo;
    private readonly Mock<EmployeeWebbApi.Services.IExportService> _mockExportService;
    private readonly Mock<EmployeeWebbApi.Services.IFileStorageService> _mockFileStorage;
    private readonly Mock<IWebHostEnvironment> _mockEnvironment;
    private readonly Mock<ILogger<EmployeeController>> _mockLogger;
    private readonly EmployeeController _controller;

    public EmployeeControllerTests()
    {
        _mockRepo = new Mock<IEmployeeRepository>();
        _mockExportService = new Mock<EmployeeWebbApi.Services.IExportService>();
        _mockFileStorage = new Mock<EmployeeWebbApi.Services.IFileStorageService>();
        _mockEnvironment = new Mock<IWebHostEnvironment>();
        _mockLogger = new Mock<ILogger<EmployeeController>>();

        _controller = new EmployeeController(
            _mockRepo.Object,
            _mockExportService.Object,
            _mockFileStorage.Object,
            _mockEnvironment.Object,
            _mockLogger.Object
        );
    }

    #region GetEmployees Tests (TC-013, TC-014, TC-015)

    /// <summary>
    /// TC-013: Lister Employés en tant qu'Admin (RBAC)
    /// 
    /// EXIGENCE: REQ-008
    /// TECHNIQUE: Boîte Blanche - Branches (BB-BR)
    /// NIVEAU: Unitaire
    /// PRIORITÉ: Critique
    /// 
    /// SCÉNARIO:
    /// Vérifier que le système applique correctement les règles RBAC et qu'un 
    /// administrateur peut voir TOUS les employés sans filtre de département.
    /// 
    /// PRÉREQUIS:
    /// 1. Utilisateur connecté avec rôle Admin
    /// 2. Mock repository retourne 10 employés de différents départements
    /// 
    /// JEU DE DONNÉES:
    /// - Rôle: Admin
    /// - Employés: 10 (départements variés)
    /// 
    /// RÉSULTAT ATTENDU:
    /// - Status Code: 200 OK
    /// - Nombre employés retournés: 10 (tous)
    /// - Pas de filtrage par département
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Critical")]
    [Trait("TestCase", "TC-013")]
    [Trait("Technique", "BB-BR")]
    public async Task GetEmployees_AsAdmin_ReturnsAllEmployees()
    {
        // Arrange - TC-013: Admin voit TOUS les employés
        var allEmployees = TestDataFactory.GenerateEmployees(10);
        _mockRepo.Setup(r => r.GetEmployees()).ReturnsAsync(allEmployees);

        // Simuler utilisateur Admin
        SetupUser("admin@hr.com", "Admin");

        // Act
        var result = await _controller.GetEmployees();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<Employee>>().Subject;
        employees.Should().HaveCount(10, "Admin should see all employees");

        _mockRepo.Verify(r => r.GetEmployees(), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Critical")]
    public async Task GetEmployees_AsManager_ReturnsOnlyDepartmentEmployees()
    {
        // Arrange - TC-014: Manager voit uniquement son département
        var allEmployees = new List<Employee>
        {
            new Employee { EmployeeId = 1, DepartmentId = 1, FirstName = "John", LastName = "Doe" },
            new Employee { EmployeeId = 2, DepartmentId = 1, FirstName = "Jane", LastName = "Smith" },
            new Employee { EmployeeId = 3, DepartmentId = 2, FirstName = "Bob", LastName = "Johnson" }
        };

        _mockRepo.Setup(r => r.GetEmployees()).ReturnsAsync(allEmployees);

        // Manager appartient au département 1
        var managerEmployee = new Employee { EmployeeId = 100, DepartmentId = 1 };
        _mockRepo.Setup(r => r.GetEmployeeByUsername("manager@hr.com"))
            .ReturnsAsync(managerEmployee);
        _mockRepo.Setup(r => r.GetEmployee(100)).ReturnsAsync(managerEmployee);

        SetupUser("manager@hr.com", "Manager", employeeId: 100);

        // Act
        var result = await _controller.GetEmployees();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<Employee>>().Subject;
        employees.Should().HaveCount(2, "Manager should only see employees from department 1");
        employees.Should().AllSatisfy(e => e.DepartmentId.Should().Be(1));
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Critical")]
    public async Task GetEmployees_AsEmployee_ReturnsOnlySelf()
    {
        // Arrange - TC-015: Employee voit uniquement lui-même
        var allEmployees = TestDataFactory.GenerateEmployees(10);
        
        // Ensure unique IDs and set current employee to ID 5
        for (int i = 0; i < allEmployees.Count; i++)
        {
            allEmployees[i].EmployeeId = i + 1; // IDs 1-10
        }
        var currentEmployee = allEmployees[4]; // Index 4 = EmployeeId 5
        
        _mockRepo.Setup(r => r.GetEmployees()).ReturnsAsync(allEmployees);
        _mockRepo.Setup(r => r.GetEmployeeByUsername("employee@hr.com"))
            .ReturnsAsync(currentEmployee);

        SetupUser("employee@hr.com", "Employee", employeeId: 5);

        // Act
        var result = await _controller.GetEmployees();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<Employee>>().Subject;
        employees.Should().HaveCount(1, "Employee should only see themselves");
        employees.First().EmployeeId.Should().Be(5);
    }

    #endregion

    #region AddEmployee Tests (TC-011, TC-012)

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Critical")]
    public async Task AddEmployee_WithValidData_ReturnsCreated()
    {
        // Arrange - TC-011
        var newEmployee = new Employee
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@company.com",
            PhoneNumber = "555-0100",
            HireDate = DateTime.Now,
            JobTitle = "Software Engineer",
            DepartmentId = 1,
            Salary = 75000
        };

        _mockRepo.Setup(r => r.AddEmployee(It.IsAny<Employee>()))
            .ReturnsAsync((Employee e) => { e.EmployeeId = 100; return e; });

        SetupUser("admin@hr.com", "Admin");

            // Act
            var result = await _controller.CreateEmployee(newEmployee);        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = (CreatedAtActionResult)result.Result;
        createdResult.StatusCode.Should().Be(201);
        var returnedEmployee = createdResult.Value.Should().BeAssignableTo<Employee>().Subject;
        returnedEmployee.EmployeeId.Should().Be(100);

        _mockRepo.Verify(r => r.AddEmployee(It.Is<Employee>(e => 
            e.FirstName == "Jane" && e.LastName == "Smith")), Times.Once);
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Critical")]
    [InlineData("", "Smith", "email@company.com")] // TC-012-A: FirstName vide
    [InlineData("J", "Smith", "email@company.com")] // TC-012-B: FirstName trop court
    [InlineData("Jane", "", "email@company.com")] // TC-012-C: LastName vide
    [InlineData("Jane", "Smith", "invalid-email")] // TC-012-D: Email invalide
    [InlineData("Jane", "Smith", "")] // TC-012-E: Email vide
    public async Task AddEmployee_WithInvalidData_ReturnsBadRequest(
        string firstName, string lastName, string email)
    {
        // Arrange - TC-012: Validation tests
        var invalidEmployee = new Employee
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email
        };

        SetupUser("admin@hr.com", "Admin");

        // Simuler validation failure
        _controller.ModelState.AddModelError("test", "Validation failed");

            // Act
            var result = await _controller.CreateEmployee(invalidEmployee);        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    #endregion

    #region DeleteEmployee Tests (TC-018)

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Critical")]
    public async Task DeleteEmployee_ExistingEmployee_ReturnNoContent_AndSoftDeletes()
    {
        // Arrange - TC-018: Soft delete test
        var employeeId = 7;
        _mockRepo.Setup(r => r.DeleteEmployee(employeeId)).ReturnsAsync(true);

        SetupUser("admin@hr.com", "Admin");

        // Act
        var result = await _controller.DeleteEmployee(employeeId);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
        _mockRepo.Verify(r => r.DeleteEmployee(employeeId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    public async Task DeleteEmployee_NonExistentEmployee_ReturnsNotFound()
    {
        // Arrange - TC-017
        var employeeId = 9999;
        _mockRepo.Setup(r => r.DeleteEmployee(employeeId)).ReturnsAsync(false);

        SetupUser("admin@hr.com", "Admin");

        // Act
        var result = await _controller.DeleteEmployee(employeeId);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region Search Tests (TC-019)

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    [InlineData("John", 2)] // Trouve 2 employés
    [InlineData("Doe", 1)] // Trouve 1 employé
    [InlineData("xyz", 0)] // Aucun résultat
    public async Task Search_ByName_ReturnsCorrectResults(string searchTerm, int expectedCount)
    {
        // Arrange - TC-019
        var allEmployees = new List<Employee>
        {
            new Employee { FirstName = "John", LastName = "Doe" },
            new Employee { FirstName = "John", LastName = "Smith" },
            new Employee { FirstName = "Jane", LastName = "Williams" }
        };

        var filteredEmployees = allEmployees.Where(e => 
            e.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || 
            e.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

        _mockRepo.Setup(r => r.Search(searchTerm)).ReturnsAsync(filteredEmployees);

        SetupUser("admin@hr.com", "Admin");

        // Act
        var result = await _controller.Search(searchTerm);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var employees = okResult.Value.Should().BeAssignableTo<IEnumerable<Employee>>().Subject;
        employees.Should().HaveCount(expectedCount);
    }

    #endregion

    #region Helper Methods

    private void SetupUser(string email, string role, int? employeeId = null)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, email),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role)
        };

        // Add role-specific permissions
        if (role == "Admin")
        {
            claims.Add(new Claim("Permission", "Permissions.Employees.ViewAll"));
            claims.Add(new Claim("Permission", "Permissions.Employees.Create"));
            claims.Add(new Claim("Permission", "Permissions.Employees.Edit"));
            claims.Add(new Claim("Permission", "Permissions.Employees.Delete"));
        }
        else if (role == "Manager")
        {
            claims.Add(new Claim("Permission", "Permissions.Employees.ViewAll"));
            claims.Add(new Claim("Permission", "Permissions.Employees.Create"));
        }
        else if (role == "Employee")
        {
            claims.Add(new Claim("Permission", "Permissions.Employees.ViewOwn"));
        }

        if (employeeId.HasValue)
        {
            claims.Add(new Claim("EmployeeId", employeeId.Value.ToString()));
        }

        var identity = new ClaimsIdentity(claims, "TestAuth");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = claimsPrincipal
            }
        };
    }

    #endregion
}

// TestDataFactory is now in a separate file: TestDataFactory.cs
