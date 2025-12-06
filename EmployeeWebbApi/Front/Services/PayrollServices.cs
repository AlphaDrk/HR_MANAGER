using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class PayrollServices : IPayrollServices
    {
        private readonly HttpClient _http;
        public PayrollServices(HttpClient http) { _http = http; }

        public async Task<Payroll> CreatePayroll(Payroll p)
        {
            var resp = await _http.PostAsJsonAsync("/api/Payrolls", p);
            resp.EnsureSuccessStatusCode();
            var r = await resp.Content.ReadFromJsonAsync<Payroll>();
            return r ?? throw new Exception("Failed to deserialize created payroll");
        }

        public async Task<bool> UpdatePayroll(int id, Payroll p)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync($"/api/Payrolls/{id}", p);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update payroll #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to update payroll #{id}: {errorContent}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error updating payroll #{id}: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeletePayroll(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Payrolls/{id}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to delete payroll #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to delete payroll #{id}: {errorContent}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error deleting payroll #{id}: {ex.Message}", ex);
            }
        }

        public async Task<Payroll> GetPayroll(int id)
        {
            var resp = await _http.GetFromJsonAsync<Payroll>($"/api/Payrolls/{id}");
            if (resp == null) throw new Exception("Payroll not found");
            return resp;
        }

        public async Task<List<Payroll>> GetPayrolls(int? employeeId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var url = "/api/Payrolls?";
            if (employeeId.HasValue)
                url += $"employeeId={employeeId.Value}&";
            if (startDate.HasValue)
                url += $"startDate={startDate.Value:yyyy-MM-dd}&";
            if (endDate.HasValue)
                url += $"endDate={endDate.Value:yyyy-MM-dd}&";
            
            url = url.TrimEnd('&', '?');
            var list = await _http.GetFromJsonAsync<List<Payroll>>(url);
            return list ?? new List<Payroll>();
        }
    }
}

