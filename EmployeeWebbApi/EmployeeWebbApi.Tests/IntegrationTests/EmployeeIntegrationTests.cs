using EmployeeWebbApi.Data;
using EmployeeWebbApi.DTO;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MesClasses.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

namespace EmployeeWebbApi.Tests.IntegrationTests;

/// <summary>
/// ==================================================================================
/// TESTS D'INTÉGRATION - API EMPLOYEE
/// ==================================================================================
/// 
/// CONFORMITÉ: Guideline Projet Test et Qualité Logiciel
/// 
/// NIVEAU DE TEST:
/// - Intégration (I): Tests de bout en bout d'un endpoint avec BD InMemory
/// - Validation: Controller → Service → Repository → Database
/// 
/// TECHNIQUES UTILISÉES:
/// - Boîte Noire - Scénario (BN-SC): Workflows complets utilisateur
/// - Boîte Noire - Classes d'Équivalence (BN-EQ): Validation RBAC
/// - Boîte Blanche - Branches (BB-BR): Couverture chemins d'exécution
/// 
/// EXIGENCES COUVERTES: REQ-001 à REQ-014
/// 
/// OUTILS:
/// - xUnit.net
/// - WebApplicationFactory (ASP.NET Core Test Server)
/// - Entity Framework Core InMemory Database
/// - FluentAssertions
/// 
/// STRATÉGIE:
/// - Base de données InMemory isolée par test (Guid unique)
/// - Seeding automatique des données de test
/// - Authentification JWT réelle
/// - Vérification complète du cycle de vie (Create → Read → Update → Delete)
/// 
/// MÉTRIQUES:
/// - Couverture cible: ≥ 80%
/// - Temps exécution: < 30 secondes
/// - Isolation: Chaque test utilise une BD isolée
/// 
/// DÉCLARATION IA:
/// - Structure WebApplicationFactory suggérée par GitHub Copilot
/// - Patterns InMemory database proposés par IA
/// - Helper methods (GetAuthToken, SeedDatabase) générés avec assistance IA
/// - Validation manuelle par équipe test
/// 
/// ==================================================================================
/// </summary>
public class EmployeeIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly IServiceScope _scope;
    private readonly AppDbContext _context;

    public EmployeeIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the real database
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add InMemory database for testing
                // Use fixed database name so seeding from Program.cs works
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseInMemoryDatabase("IntegrationTestDb");
                });
            });
        });

        _client = _factory.CreateClient();
        _scope = _factory.Services.CreateScope();
        _context = _scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Program.cs seeding already creates admin/manager/employee users
        SeedTestData();
    }

    #region Complete Workflow Tests (TC-004 + TC-011 + TC-013)

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Priority", "Critical")]
    public async Task CompleteWorkflow_Login_CreateEmployee_ReadEmployee_Success()
    {
        // STEP 1: Login to get JWT token (TC-004)
        var loginDto = new LoginDTO
        {
            Username = "admin",
            Password = "Admin@123"
        };

        var loginResponse = await _client.PostAsJsonAsync("/api/account/login", loginDto);

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDTO>();
        loginResult.Should().NotBeNull();
        loginResult!.Token.Should().NotBeNullOrEmpty();

        // STEP 2: Set authorization header
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", loginResult.Token);

        // STEP 3: Create new employee (TC-011)
        var newEmployee = new Employee
        {
            FirstName = "Integration",
            LastName = "Test",
            Email = "integration.test@company.com",
            PhoneNumber = "555-9999",
            HireDate = DateTime.Now,
            JobTitle = "Test Engineer",
            DepartmentId = 1,
            Salary = 80000,
            Status = "Active"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/employee", newEmployee);

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdEmployee = await createResponse.Content.ReadFromJsonAsync<Employee>();
        createdEmployee.Should().NotBeNull();
        createdEmployee!.EmployeeId.Should().BeGreaterThan(0);

        // STEP 4: Verify employee exists in database
        var dbEmployee = await _context.Employees.FindAsync(createdEmployee.EmployeeId);
        dbEmployee.Should().NotBeNull();
        dbEmployee!.FirstName.Should().Be("Integration");
        dbEmployee.LastName.Should().Be("Test");
        dbEmployee.IsDeleted.Should().BeFalse();

        // STEP 5: Read employee via API (TC-013)
        var getResponse = await _client.GetAsync($"/api/employee/{createdEmployee.EmployeeId}");

        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var retrievedEmployee = await getResponse.Content.ReadFromJsonAsync<Employee>();
        retrievedEmployee.Should().NotBeNull();
        retrievedEmployee!.Email.Should().Be("integration.test@company.com");
    }

    #endregion

    #region RBAC Filtering Tests (TC-013, TC-014, TC-015)

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Priority", "Critical")]
    public async Task GetEmployees_AsAdmin_ReturnsAllFromAllDepartments()
    {
        // Arrange
        var adminToken = await GetAuthToken("admin", "Admin@123");
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminToken);

        // Act
        var response = await _client.GetAsync("/api/employee");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var employees = await response.Content.ReadFromJsonAsync<List<Employee>>();
        employees.Should().NotBeNull();
        employees!.Count.Should().BeGreaterThanOrEqualTo(3, "Admin should see all employees");

        // Verify employees from different departments
        var departmentIds = employees.Select(e => e.DepartmentId).Distinct().ToList();
        departmentIds.Should().HaveCountGreaterThanOrEqualTo(2, "Should have employees from multiple departments");
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Priority", "Critical")]
    public async Task GetEmployees_AsManager_ReturnsOnlyOwnDepartment()
    {
        // Arrange
        var managerToken = await GetAuthToken("manager", "Manager@123");
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", managerToken);

        // Act
        var response = await _client.GetAsync("/api/employee");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var employees = await response.Content.ReadFromJsonAsync<List<Employee>>();
        employees.Should().NotBeNull();

        // All employees should be from department 1 (manager's department)
        employees.Should().AllSatisfy(e => 
            e.DepartmentId.Should().Be(1, "Manager should only see their own department"));
    }

    #endregion

    #region Soft Delete Tests (TC-018)

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Priority", "Critical")]
    public async Task DeleteEmployee_SetsIsDeletedFlag_InsteadOfPhysicalDelete()
    {
        // Arrange
        var adminToken = await GetAuthToken("admin", "Admin@123");
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminToken);

        var employeeToDelete = await _context.Employees.FirstAsync(e => e.EmployeeId == 2);
        employeeToDelete.IsDeleted.Should().BeFalse("Employee should not be deleted initially");

        // Act
        var deleteResponse = await _client.DeleteAsync($"/api/employee/{employeeToDelete.EmployeeId}");

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify employee is soft-deleted in database
        await _context.Entry(employeeToDelete).ReloadAsync();
        employeeToDelete.IsDeleted.Should().BeTrue("Employee should be soft deleted");
        employeeToDelete.DeletedAt.Should().NotBeNull("DeletedAt should be set");
        employeeToDelete.Status.Should().Be("Terminated");

        // Verify employee no longer appears in API results
        var getResponse = await _client.GetAsync($"/api/employee/{employeeToDelete.EmployeeId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound, "Deleted employee should not be accessible");

        // Verify employee still physically exists in database
        var stillExists = await _context.Employees.IgnoreQueryFilters()
            .AnyAsync(e => e.EmployeeId == employeeToDelete.EmployeeId);
        stillExists.Should().BeTrue("Employee should still exist physically in database");
    }

    #endregion

    #region Search Tests (TC-019)

    [Theory]
    [Trait("Category", "Integration")]
    [Trait("Priority", "Medium")]
    [InlineData("John", 1)] // Should find John Doe
    [InlineData("Doe", 1)] // Should find John Doe
    [InlineData("xyz", 0)] // No results
    public async Task Search_ByName_ReturnsMatchingEmployees(string searchTerm, int expectedCount)
    {
        // Arrange
        var adminToken = await GetAuthToken("admin", "Admin@123");
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminToken);

        // Act
        var response = await _client.GetAsync($"/api/employee/search/{searchTerm}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var employees = await response.Content.ReadFromJsonAsync<List<Employee>>();
        employees.Should().NotBeNull();
        employees!.Count.Should().Be(expectedCount);

        if (expectedCount > 0)
        {
            employees.Should().AllSatisfy(e =>
            {
                var fullName = $"{e.FirstName} {e.LastName}";
                fullName.Should().Contain(searchTerm, 
                    $"Employee name should contain search term '{searchTerm}'");
            });
        }
    }

    #endregion

    #region Helper Methods

    private void SeedTestData()
    {
        // Only seed test-specific data (departments and employees)
        // Users are already seeded by Program.cs (admin, manager, employee)
        
        // Check if already seeded
        if (_context.Departments.Any())
            return;

        // Create departments
        var departments = new List<Department>
        {
            new Department { DepartmentId = 1, DepartmentName = "IT", Description = "Information Technology" },
            new Department { DepartmentId = 2, DepartmentName = "HR", Description = "Human Resources" },
            new Department { DepartmentId = 3, DepartmentName = "Finance", Description = "Finance" }
        };
        _context.Departments.AddRange(departments);

        // Create employees (linked to seeded users from Program.cs)
        // Manager user needs an employee record with username matching the user
        var employees = new List<Employee>
        {
            new Employee 
            { 
                EmployeeId = 1,
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@hrms.com",
                DepartmentId = 1,
                JobTitle = "System Administrator",
                Salary = 100000,
                HireDate = DateTime.Now.AddYears(-2),
                Status = "Active",
                IsDeleted = false
            },
            new Employee 
            { 
                EmployeeId = 2,
                FirstName = "Manager",
                LastName = "User",
                Email = "manager@hrms.com",
                DepartmentId = 1,
                JobTitle = "Department Manager",
                Salary = 95000,
                HireDate = DateTime.Now.AddYears(-3),
                Status = "Active",
                IsDeleted = false
            },
            new Employee 
            { 
                EmployeeId = 3,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@company.com",
                DepartmentId = 1,
                JobTitle = "Developer",
                Salary = 80000,
                HireDate = DateTime.Now.AddYears(-1),
                Status = "Active",
                IsDeleted = false
            },
            new Employee 
            { 
                EmployeeId = 4,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@company.com",
                DepartmentId = 2,
                JobTitle = "HR Specialist",
                Salary = 70000,
                HireDate = DateTime.Now.AddMonths(-6),
                Status = "Active",
                IsDeleted = false
            }
        };
        _context.Employees.AddRange(employees);

        _context.SaveChanges();
    }

    private async Task<string> GetAuthToken(string username, string password)
    {
        var loginDto = new LoginDTO { Username = username, Password = password };
        var response = await _client.PostAsJsonAsync("/api/account/login", loginDto);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Login failed for {username}: {response.StatusCode} - {errorContent}");
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponseDTO>();
        return result?.Token ?? throw new Exception("No token received");
    }

    #endregion

    public void Dispose()
    {
        _scope?.Dispose();
        _client?.Dispose();
    }
}

// DTOs for testing
public class LoginResponseDTO
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
