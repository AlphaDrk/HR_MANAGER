using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using BlazorApp2.Services;
using BlazorApp2.Services.HttpMessageHandlerMocks;
using Xunit;

namespace Front.Tests
{
    public class EmployeeServicesTests
    {
        [Fact]
        public async Task GetEmployees_Returns_List()
        {
            var sample = JsonSerializer.Serialize(new[] { new { EmployeeId = 1, FirstName = "A", LastName = "B", Email = "a@b.com", DepartmentId = 1 } });
            var handler = new MockHttpMessageHandler((req, ct) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(sample, System.Text.Encoding.UTF8, "application/json")
            }));

            var http = new HttpClient(handler) { BaseAddress = new System.Uri("http://localhost") };
            var svc = new EmployeeServices(http);
            var list = await svc.GetEmployees();
            Assert.NotNull(list);
            Assert.NotEmpty(list);
        }
    }
}
