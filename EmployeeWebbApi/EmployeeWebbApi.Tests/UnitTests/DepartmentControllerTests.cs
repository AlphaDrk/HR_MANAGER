using EmployeeWebbApi.Controllers;
using EmployeeWebbApi.Repositories;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MesClasses.Models;
using Moq;
using System.Security.Claims;
using Xunit;

namespace EmployeeWebbApi.Tests.UnitTests;

/// <summary>
/// ==================================================================================
/// TESTS UNITAIRES - DEPARTMENTCONTROLLER
/// ==================================================================================
/// 
/// CONFORMITÉ: Guideline Projet Test et Qualité Logiciel
/// 
/// EXIGENCES COUVERTES:
/// - REQ-019: Créer département
/// - REQ-020: Modifier département
/// - REQ-021: Lister départements
/// - REQ-022: Assigner employé à département
/// 
/// TECHNIQUES UTILISÉES:
/// - Boîte Noire - Classes d'Équivalence (BN-EQ)
/// - Boîte Noire - Valeurs Limites (BN-VL)
/// 
/// DÉCLARATION IA:
/// - Tests générés avec GitHub Copilot (Claude Sonnet 4.5)
/// - Validation manuelle par équipe test
/// 
/// ==================================================================================
/// </summary>
public class DepartmentControllerTests
{
    private readonly Mock<IDepartmentRepository> _mockRepo;
    private readonly Mock<ILogger<DepartmentController>> _mockLogger;
    private readonly DepartmentController _controller;

    public DepartmentControllerTests()
    {
        _mockRepo = new Mock<IDepartmentRepository>();
        _mockLogger = new Mock<ILogger<DepartmentController>>();

        _controller = new DepartmentController(
            _mockRepo.Object,
            _mockLogger.Object
        );

        SetupUser("admin@hr.com", "Admin");
    }

    #region GetAllDepartments Tests (TC-030, TC-031)

    /// <summary>
    /// TC-030: Lister tous les départements
    /// 
    /// EXIGENCE: REQ-021
    /// TECHNIQUE: Boîte Noire - Classes d'Équivalence (BN-EQ)
    /// PRIORITÉ: Haute
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("TestCase", "TC-030")]
    [Trait("Technique", "BN-EQ")]
    public async Task GetAllDepartments_ReturnsAllDepartments()
    {
        // Arrange
        var departments = new List<Department>
        {
            new Department { DepartmentId = 1, DepartmentName = "IT", Description = "Information Technology" },
            new Department { DepartmentId = 2, DepartmentName = "HR", Description = "Human Resources" },
            new Department { DepartmentId = 3, DepartmentName = "Finance", Description = "Finance" }
        };

        _mockRepo.Setup(r => r.GetAllDepartmentsAsync()).ReturnsAsync(departments);

        // Act
        var result = await _controller.GetAllDepartments();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedDepts = okResult.Value.Should().BeAssignableTo<IEnumerable<Department>>().Subject;
        returnedDepts.Should().HaveCount(3);
    }

    /// <summary>
    /// TC-031: Lister départements quand aucun n'existe
    /// 
    /// EXIGENCE: REQ-021
    /// TECHNIQUE: Boîte Noire - Valeurs Limites (BN-VL)
    /// PRIORITÉ: Moyenne
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    [Trait("TestCase", "TC-031")]
    [Trait("Technique", "BN-VL")]
    public async Task GetAllDepartments_WhenEmpty_ReturnsEmptyList()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllDepartmentsAsync())
            .ReturnsAsync(new List<Department>());

        // Act
        var result = await _controller.GetAllDepartments();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedDepts = okResult.Value.Should().BeAssignableTo<IEnumerable<Department>>().Subject;
        returnedDepts.Should().BeEmpty();
    }

    #endregion

    #region GetDepartment Tests (TC-032, TC-033)

    /// <summary>
    /// TC-032: Récupérer département par ID valide
    /// 
    /// EXIGENCE: REQ-021
    /// TECHNIQUE: Boîte Noire - Classes d'Équivalence (BN-EQ)
    /// PRIORITÉ: Haute
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("TestCase", "TC-032")]
    public async Task GetDepartment_WithValidId_ReturnsDepartment()
    {
        // Arrange
        var department = new Department 
        { 
            DepartmentId = 1, 
            DepartmentName = "IT", 
            Description = "Information Technology" 
        };

        _mockRepo.Setup(r => r.GetDepartmentByIdAsync(1)).ReturnsAsync(department);

        // Act
        var result = await _controller.GetDepartment(1);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedDept = okResult.Value.Should().BeOfType<Department>().Subject;
        returnedDept.DepartmentId.Should().Be(1);
        returnedDept.DepartmentName.Should().Be("IT");
    }

    /// <summary>
    /// TC-033: Récupérer département par ID inexistant
    /// 
    /// EXIGENCE: REQ-021
    /// TECHNIQUE: Boîte Noire - Classes d'Équivalence (BN-EQ)
    /// PRIORITÉ: Moyenne
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    [Trait("TestCase", "TC-033")]
    public async Task GetDepartment_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetDepartmentByIdAsync(9999))
            .ReturnsAsync((Department?)null);

        // Act
        var result = await _controller.GetDepartment(9999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region CreateDepartment Tests (TC-034, TC-035, TC-036)

    /// <summary>
    /// TC-034: Créer département avec données valides
    /// 
    /// EXIGENCE: REQ-019
    /// TECHNIQUE: Boîte Noire - Classes d'Équivalence (BN-EQ)
    /// PRIORITÉ: Critique
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Critical")]
    [Trait("TestCase", "TC-034")]
    [Trait("Technique", "BN-EQ")]
    public async Task CreateDepartment_WithValidData_ReturnsCreated()
    {
        // Arrange
        var newDepartment = new Department
        {
            DepartmentName = "Marketing",
            Description = "Marketing Department"
        };

        var createdDepartment = new Department
        {
            DepartmentId = 4,
            DepartmentName = "Marketing",
            Description = "Marketing Department"
        };

        _mockRepo.Setup(r => r.GetAllDepartmentsAsync())
            .ReturnsAsync(new List<Department>()); // No existing departments
        _mockRepo.Setup(r => r.CreateDepartmentAsync(It.IsAny<Department>()))
            .ReturnsAsync(createdDepartment);

        // Act
        var result = await _controller.CreateDepartment(newDepartment);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.StatusCode.Should().Be(201);
        var returnedDept = createdResult.Value.Should().BeOfType<Department>().Subject;
        returnedDept.DepartmentId.Should().Be(4);
    }

    /// <summary>
    /// TC-035: Créer département avec nom dupliqué
    /// 
    /// EXIGENCE: REQ-019
    /// TECHNIQUE: Boîte Noire - Classes d'Équivalence (BN-EQ)
    /// PRIORITÉ: Haute
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("TestCase", "TC-035")]
    public async Task CreateDepartment_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var existingDepartments = new List<Department>
        {
            new Department { DepartmentId = 1, DepartmentName = "IT" }
        };

        var newDepartment = new Department
        {
            DepartmentName = "IT", // Duplicate name!
            Description = "Another IT"
        };

        _mockRepo.Setup(r => r.GetAllDepartmentsAsync())
            .ReturnsAsync(existingDepartments);

        // Act
        var result = await _controller.CreateDepartment(newDepartment);

        // Assert
        var conflictResult = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflictResult.StatusCode.Should().Be(409);
    }

    /// <summary>
    /// TC-036: Créer département avec données invalides
    /// 
    /// EXIGENCE: REQ-019
    /// TECHNIQUE: Boîte Noire - Valeurs Limites (BN-VL)
    /// PRIORITÉ: Haute
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("TestCase", "TC-036")]
    [Trait("Technique", "BN-VL")]
    public async Task CreateDepartment_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var invalidDepartment = new Department
        {
            DepartmentName = "" // Invalid - empty name
        };

        _controller.ModelState.AddModelError("DepartmentName", "Department name is required");

        // Act
        var result = await _controller.CreateDepartment(invalidDepartment);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    #endregion

    #region UpdateDepartment Tests (TC-037, TC-038)

    /// <summary>
    /// TC-037: Modifier département avec données valides
    /// 
    /// EXIGENCE: REQ-020
    /// TECHNIQUE: Boîte Noire - Classes d'Équivalence (BN-EQ)
    /// PRIORITÉ: Haute
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("TestCase", "TC-037")]
    public async Task UpdateDepartment_WithValidData_ReturnsOk()
    {
        // Arrange
        var updatedDepartment = new Department
        {
            DepartmentId = 1,
            DepartmentName = "IT Updated",
            Description = "Updated description"
        };

        _mockRepo.Setup(r => r.GetAllDepartmentsAsync())
            .ReturnsAsync(new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            });
        _mockRepo.Setup(r => r.UpdateDepartmentAsync(1, It.IsAny<Department>()))
            .ReturnsAsync(updatedDepartment);

        // Act
        var result = await _controller.UpdateDepartment(1, updatedDepartment);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedDept = okResult.Value.Should().BeOfType<Department>().Subject;
        returnedDept.DepartmentName.Should().Be("IT Updated");
    }

    /// <summary>
    /// TC-038: Modifier département inexistant
    /// 
    /// EXIGENCE: REQ-020
    /// TECHNIQUE: Boîte Noire - Classes d'Équivalence (BN-EQ)
    /// PRIORITÉ: Moyenne
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    [Trait("TestCase", "TC-038")]
    public async Task UpdateDepartment_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var department = new Department
        {
            DepartmentId = 9999,
            DepartmentName = "Test"
        };

        _mockRepo.Setup(r => r.GetAllDepartmentsAsync())
            .ReturnsAsync(new List<Department>());
        _mockRepo.Setup(r => r.UpdateDepartmentAsync(9999, It.IsAny<Department>()))
            .ReturnsAsync((Department?)null);

        // Act
        var result = await _controller.UpdateDepartment(9999, department);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region DeleteDepartment Tests (TC-039, TC-040)

    /// <summary>
    /// TC-039: Supprimer département existant
    /// 
    /// EXIGENCE: REQ-019
    /// TECHNIQUE: Boîte Noire - Classes d'Équivalence (BN-EQ)
    /// PRIORITÉ: Haute
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("TestCase", "TC-039")]
    public async Task DeleteDepartment_WithValidId_ReturnsNoContent()
    {
        // Arrange
        _mockRepo.Setup(r => r.DeleteDepartmentAsync(1)).ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteDepartment(1);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    /// <summary>
    /// TC-040: Supprimer département inexistant
    /// 
    /// EXIGENCE: REQ-019
    /// TECHNIQUE: Boîte Noire - Classes d'Équivalence (BN-EQ)
    /// PRIORITÉ: Moyenne
    /// </summary>
    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    [Trait("TestCase", "TC-040")]
    public async Task DeleteDepartment_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        _mockRepo.Setup(r => r.DeleteDepartmentAsync(9999)).ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteDepartment(9999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region Helper Methods

    private void SetupUser(string email, string role)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, email),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim("Permission", "Permissions.Departments.View"),
            new Claim("Permission", "Permissions.Departments.Manage")
        };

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
