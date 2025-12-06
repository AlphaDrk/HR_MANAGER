using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using BlazorApp2.Models;
using BlazorApp2.Services;
using BlazorApp2.Services.HttpMessageHandlerMocks;
using Xunit;

namespace Front.Tests
{
    public class UpdateMethodsTests
    {
        [Fact]
        public async Task UpdateLeave_Returns_True_On_Success()
        {
            // Arrange
            var leave = new Leave { LeaveId = 1, StartDate = System.DateTime.Now, EndDate = System.DateTime.Now.AddDays(1) };
            var handler = new MockHttpMessageHandler((req, ct) =>
            {
                Assert.Equal(HttpMethod.Put, req.Method);
                Assert.Contains("/api/Leaves/1", req.RequestUri.ToString());
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            });

            var http = new HttpClient(handler) { BaseAddress = new System.Uri("http://localhost") };
            var svc = new LeavesServices(http);

            // Act
            var result = await svc.UpdateLeave(1, leave);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UpdateTraining_Returns_True_On_Success()
        {
            // Arrange
            var training = new Training { TrainingId = 1, Title = "Test Training", Description = "Test", StartDate = System.DateTime.Now, EndDate = System.DateTime.Now.AddDays(5), Trainer = "John" };
            var handler = new MockHttpMessageHandler((req, ct) =>
            {
                Assert.Equal(HttpMethod.Put, req.Method);
                Assert.Contains("/api/Trainings/1", req.RequestUri.ToString());
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            });

            var http = new HttpClient(handler) { BaseAddress = new System.Uri("http://localhost") };
            var svc = new TrainingServices(http);

            // Act
            var result = await svc.UpdateTraining(1, training);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UpdateContract_Returns_True_On_Success()
        {
            // Arrange
            var contract = new Contract { ContractId = 1, ContractType = "Permanent", StartDate = System.DateTime.Now };
            var handler = new MockHttpMessageHandler((req, ct) =>
            {
                Assert.Equal(HttpMethod.Put, req.Method);
                Assert.Contains("/api/Contracts/1", req.RequestUri.ToString());
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            });

            var http = new HttpClient(handler) { BaseAddress = new System.Uri("http://localhost") };
            var svc = new ContractServices(http);

            // Act
            var result = await svc.UpdateContract(1, contract);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task UpdateEvaluation_Returns_True_On_Success()
        {
            // Arrange
            var evaluation = new PerformanceEvaluation { EvaluationId = 1, EmployeeId = 1, EvaluationPeriod = "Q1", PerformanceRating = 4, Objectives = "Test", EvaluatorComments = "Good" };
            var handler = new MockHttpMessageHandler((req, ct) =>
            {
                Assert.Equal(HttpMethod.Put, req.Method);
                Assert.Contains("/api/PerformanceEvaluations/1", req.RequestUri.ToString());
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            });

            var http = new HttpClient(handler) { BaseAddress = new System.Uri("http://localhost") };
            var svc = new PerformanceServices(http);

            // Act
            var result = await svc.UpdateEvaluation(1, evaluation);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteLeave_Returns_True_On_Success()
        {
            // Arrange
            var handler = new MockHttpMessageHandler((req, ct) =>
            {
                Assert.Equal(HttpMethod.Delete, req.Method);
                Assert.Contains("/api/Leaves/1", req.RequestUri.ToString());
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            });

            var http = new HttpClient(handler) { BaseAddress = new System.Uri("http://localhost") };
            var svc = new LeavesServices(http);

            // Act
            var result = await svc.DeleteLeave(1);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task GetLeave_Returns_Leave()
        {
            // Arrange
            var leave = new Leave { LeaveId = 1, StartDate = System.DateTime.Now };
            var sample = JsonSerializer.Serialize(leave);
            var handler = new MockHttpMessageHandler((req, ct) =>
            {
                Assert.Equal(HttpMethod.Get, req.Method);
                Assert.Contains("/api/Leaves/1", req.RequestUri.ToString());
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(sample, System.Text.Encoding.UTF8, "application/json")
                });
            });

            var http = new HttpClient(handler) { BaseAddress = new System.Uri("http://localhost") };
            var svc = new LeavesServices(http);

            // Act
            var result = await svc.GetLeave(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.LeaveId);
        }
    }
}
