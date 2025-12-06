using BlazorApp2.Services;
using BlazorApp2.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using System.Net.Http;

namespace BlazorApp2
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // Configure named HttpClient to attach auth header when token present
            builder.Services.AddScoped<AuthHeaderHandler>();
            builder.Services.AddScoped<UserState>();
            builder.Services.AddScoped<AuthorizationService>();
            builder.Services.AddScoped<ConfirmService>();
            builder.Services.AddScoped<ToastService>();
            builder.Services.AddScoped<LayoutState>();
            builder.Services.AddScoped<ThemeService>();
            builder.Services.AddScoped<IEmployeeAccessService, EmployeeAccessService>();

            // Create a separate HttpClient for AuthService (login/register don't need auth tokens)
            builder.Services.AddHttpClient("Auth", client =>
            {
                client.BaseAddress = new Uri("http://localhost:5069");
            });

            // Create HttpClient with AuthHeaderHandler for authenticated requests
            builder.Services.AddHttpClient("API", client =>
            {
                client.BaseAddress = new Uri("http://localhost:5069");
            }).AddHttpMessageHandler<AuthHeaderHandler>();

            // Provide default HttpClient by resolving factory client so existing services can inject HttpClient
            builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"));

            // Register AuthService with BOTH HttpClients (Auth for login/register, API for verify)
            builder.Services.AddScoped<IAuthService>(sp =>
            {
                var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
                var authenticatedClient = httpClientFactory.CreateClient("API"); // For verify endpoint
                var authClient = httpClientFactory.CreateClient("Auth"); // For login/register
                var js = sp.GetRequiredService<IJSRuntime>();
                var userState = sp.GetRequiredService<UserState>();
                return new AuthService(authenticatedClient, authClient, js, userState);
            });

            builder.Services.AddScoped<IDepartementServices, DepartementServices>();
            // New services for backend entities
            builder.Services.AddScoped<IEmployeeServices, EmployeeServices>();
            builder.Services.AddScoped<ILeavesServices, LeavesServices>();
            builder.Services.AddScoped<ITrainingServices, TrainingServices>();
            builder.Services.AddScoped<IContractServices, ContractServices>();
            builder.Services.AddScoped<IPerformanceServices, PerformanceServices>();
            
            // New entity services
            builder.Services.AddScoped<IProjectServices, ProjectServices>();
            builder.Services.AddScoped<IPositionServices, PositionServices>();
            builder.Services.AddScoped<IDocumentServices, DocumentServices>();
            builder.Services.AddScoped<INotificationServices, NotificationServices>();
            builder.Services.AddScoped<IPayrollServices, PayrollServices>();
            builder.Services.AddScoped<IAnalyticsServices, AnalyticsServices>();
            builder.Services.AddScoped<IExportService, ExportService>();
            builder.Services.AddScoped<IDashboardServices, DashboardServices>();
            builder.Services.AddScoped<IUserManagementService, UserManagementService>();
           
            await builder.Build().RunAsync();
        }
    }
}
