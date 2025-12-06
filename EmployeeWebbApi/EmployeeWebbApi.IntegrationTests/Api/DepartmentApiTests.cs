using EmployeeWebbApi.Data;
using MesClasses.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;
using System.Text.Json;
using Microsoft.AspNetCore.TestHost;
using EmployeeWebbApi.IntegrationTests.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.TestHost;
using System.Security.Claims;

namespace EmployeeWebbApi.IntegrationTests.Api
{
    public class DepartmentApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly WebApplicationFactory<Program> _factory;

        public DepartmentApiTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    // Remove existing DbContext
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }
                    
                    // Add in-memory database for testing
                    services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid().ToString());
                    });

                    // Remove existing authentication and add test authentication
                    services.AddAuthentication(options =>
                    {
                        options.DefaultAuthenticateScheme = "Test";
                        options.DefaultChallengeScheme = "Test";
                    })
                    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, TestAuthHandler>("Test", options => { });
                });
            });

            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetAllDepartments_ReturnsSuccessStatusCode()
        {
            // Act
            var response = await _client.GetAsync("/api/Department");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetAllDepartments_ReturnsJsonContentType()
        {
            // Act
            var response = await _client.GetAsync("/api/Department");

            // Assert
            response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
        }

        [Fact]
        public async Task CreateDepartment_ReturnsCreatedStatusCode()
        {
            // Arrange
            var newDepartment = new Department
            {
                DepartmentName = "Engineering"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/Department", newDepartment);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        [Fact]
        public async Task CreateDepartment_ReturnsCreatedDepartmentWithId()
        {
            // Arrange
            var newDepartment = new Department
            {
                DepartmentName = "Marketing"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/Department", newDepartment);
            var createdDepartment = await response.Content.ReadFromJsonAsync<Department>();

            // Assert
            createdDepartment.Should().NotBeNull();
            createdDepartment.DepartmentId.Should().BeGreaterThan(0);
            createdDepartment.DepartmentName.Should().Be("Marketing");
        }

        [Fact]
        public async Task GetDepartmentById_ReturnsCorrectDepartment()
        {
            // Arrange - Create a department first
            var newDepartment = new Department
            {
                DepartmentName = "Sales"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/Department", newDepartment);
            var createdDepartment = await createResponse.Content.ReadFromJsonAsync<Department>();

            // Act
            var response = await _client.GetAsync($"/api/Department/{createdDepartment.DepartmentId}");
            var retrievedDepartment = await response.Content.ReadFromJsonAsync<Department>();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            retrievedDepartment.Should().NotBeNull();
            retrievedDepartment.DepartmentId.Should().Be(createdDepartment.DepartmentId);
            retrievedDepartment.DepartmentName.Should().Be("Sales");
        }

        [Fact]
        public async Task GetDepartmentById_ReturnsNotFound_WhenDepartmentDoesNotExist()
        {
            // Act
            var response = await _client.GetAsync("/api/Department/99999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task UpdateDepartment_ReturnsOkStatusCode()
        {
            // Arrange - Create a department first
            var newDepartment = new Department
            {
                DepartmentName = "Operations"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/Department", newDepartment);
            var createdDepartment = await createResponse.Content.ReadFromJsonAsync<Department>();

            // Update the department
            createdDepartment.DepartmentName = "Operations & Logistics";

            // Act
            var response = await _client.PutAsJsonAsync($"/api/Department/{createdDepartment.DepartmentId}", createdDepartment);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task UpdateDepartment_UpdatesCorrectly()
        {
            // Arrange - Create a department first
            var newDepartment = new Department
            {
                DepartmentName = "Finance"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/Department", newDepartment);
            var createdDepartment = await createResponse.Content.ReadFromJsonAsync<Department>();

            // Update the department
            createdDepartment.DepartmentName = "Finance & Accounting";

            // Act
            var updateResponse = await _client.PutAsJsonAsync($"/api/Department/{createdDepartment.DepartmentId}", createdDepartment);
            var updatedDepartment = await updateResponse.Content.ReadFromJsonAsync<Department>();

            // Verify the update
            var getResponse = await _client.GetAsync($"/api/Department/{createdDepartment.DepartmentId}");
            var retrievedDepartment = await getResponse.Content.ReadFromJsonAsync<Department>();

            // Assert
            retrievedDepartment.Should().NotBeNull();
            retrievedDepartment.DepartmentName.Should().Be("Finance & Accounting");
        }

        [Fact]
        public async Task UpdateDepartment_ReturnsNotFound_WhenDepartmentDoesNotExist()
        {
            // Arrange
            var department = new Department
            {
                DepartmentId = 99999,
                DepartmentName = "Nonexistent"
            };

            // Act
            var response = await _client.PutAsJsonAsync("/api/Department/99999", department);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task DeleteDepartment_ReturnsNoContentStatusCode()
        {
            // Arrange - Create a department first
            var newDepartment = new Department
            {
                DepartmentName = "Temporary Dept"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/Department", newDepartment);
            var createdDepartment = await createResponse.Content.ReadFromJsonAsync<Department>();

            // Act
            var response = await _client.DeleteAsync($"/api/Department/{createdDepartment.DepartmentId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task DeleteDepartment_DeletesCorrectly()
        {
            // Arrange - Create a department first
            var newDepartment = new Department
            {
                DepartmentName = "Another Temp Dept"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/Department", newDepartment);
            var createdDepartment = await createResponse.Content.ReadFromJsonAsync<Department>();

            // Act
            await _client.DeleteAsync($"/api/Department/{createdDepartment.DepartmentId}");

            // Verify deletion
            var getResponse = await _client.GetAsync($"/api/Department/{createdDepartment.DepartmentId}");

            // Assert
            getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task DeleteDepartment_ReturnsNotFound_WhenDepartmentDoesNotExist()
        {
            // Act
            var response = await _client.DeleteAsync("/api/Department/99999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task CreateDepartment_ReturnsBadRequest_WhenDuplicateName()
        {
            // Arrange - Create first department
            var department1 = new Department
            {
                DepartmentName = "Unique Name"
            };
            await _client.PostAsJsonAsync("/api/Department", department1);

            // Try to create duplicate
            var department2 = new Department
            {
                DepartmentName = "Unique Name"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/Department", department2);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task FullCrudWorkflow_WorksCorrectly()
        {
            // Create
            var newDepartment = new Department
            {
                DepartmentName = "CRUD Test Dept"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/Department", newDepartment);
            createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await createResponse.Content.ReadFromJsonAsync<Department>();

            // Read
            var readResponse = await _client.GetAsync($"/api/Department/{created.DepartmentId}");
            readResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var read = await readResponse.Content.ReadFromJsonAsync<Department>();
            read.DepartmentName.Should().Be("CRUD Test Dept");

            // Update
            read.DepartmentName = "CRUD Test Dept Updated";
            var updateResponse = await _client.PutAsJsonAsync($"/api/Department/{read.DepartmentId}", read);
            updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            // Verify Update
            var verifyResponse = await _client.GetAsync($"/api/Department/{read.DepartmentId}");
            var verified = await verifyResponse.Content.ReadFromJsonAsync<Department>();
            verified.DepartmentName.Should().Be("CRUD Test Dept Updated");

            // Delete
            var deleteResponse = await _client.DeleteAsync($"/api/Department/{read.DepartmentId}");
            deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // Verify Deletion
            var finalResponse = await _client.GetAsync($"/api/Department/{read.DepartmentId}");
            finalResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}
