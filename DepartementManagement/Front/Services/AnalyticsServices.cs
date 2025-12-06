using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class AnalyticsServices : IAnalyticsServices
    {
        private readonly HttpClient _http;
        public AnalyticsServices(HttpClient http) { _http = http; }

        public async Task<Analytics> GetDashboard()
        {
            var resp = await _http.GetFromJsonAsync<Analytics>("/api/Analytics/dashboard");
            if (resp == null) throw new Exception("Failed to get analytics data");
            return resp;
        }
    }
}

