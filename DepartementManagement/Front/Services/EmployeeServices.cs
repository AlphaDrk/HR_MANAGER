using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class EmployeeServices : IEmployeeServices
    {
        private readonly HttpClient _http;
        public EmployeeServices(HttpClient http) { _http = http; }

        public async Task<Employee> CreateEmployee(Employee employee)
        {
            var resp = await _http.PostAsJsonAsync("/api/Employee", employee);
            
            if (!resp.IsSuccessStatusCode)
            {
                var errorContent = await resp.Content.ReadAsStringAsync();
                throw new Exception($"Failed to create employee: {errorContent}");
            }
            
            var r = await resp.Content.ReadFromJsonAsync<Employee>();
            return r ?? throw new Exception("Failed to deserialize created employee");
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Employee/{id}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to delete employee #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to delete employee #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error deleting employee #{id}: {ex.Message}", ex);
            }
        }

        public async Task<Employee> GetEmployee(int id)
        {
            var resp = await _http.GetFromJsonAsync<Employee>($"/api/Employee/{id}");
            if (resp == null) throw new Exception("Employee not found");
            return resp;
        }

        public async Task<List<Employee>> GetEmployees()
        {
            var list = await _http.GetFromJsonAsync<List<Employee>>("/api/Employee");
            return list ?? new List<Employee>();
        }

        public async Task<List<Employee>> Search(string name)
        {
            var list = await _http.GetFromJsonAsync<List<Employee>>($"/api/Employee/search/{name}");
            return list ?? new List<Employee>();
        }

        public async Task<bool> UpdateEmployee(int id, Employee employee)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync($"/api/Employee/{id}", employee);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update employee #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to update employee #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error updating employee #{id}: {ex.Message}", ex);
            }
        }

        public async Task<BulkDeleteResult> BulkDelete(List<int> ids)
        {
            var resp = await _http.PostAsJsonAsync("/api/Employee/bulk/delete", new { Ids = ids });
            resp.EnsureSuccessStatusCode();
            var result = await resp.Content.ReadFromJsonAsync<BulkDeleteResult>();
            return result ?? new BulkDeleteResult { Message = "Unknown error" };
        }

        public async Task<List<Employee>> BulkExport(List<int> ids)
        {
            var resp = await _http.PostAsJsonAsync("/api/Employee/bulk/export", new { Ids = ids });
            resp.EnsureSuccessStatusCode();
            var employees = await resp.Content.ReadFromJsonAsync<List<Employee>>();
            return employees ?? new List<Employee>();
        }

        public async Task<bool> AssignToPosition(int employeeId, int positionId)
        {
            try
            {
                var resp = await _http.PostAsJsonAsync($"/api/Employee/{employeeId}/assign-position", new { positionId });
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to assign employee to position. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to assign employee to position: {errorContent}";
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
                throw new HttpRequestException($"Error assigning employee to position: {ex.Message}", ex);
            }
        }

        public async Task<bool> RemoveFromPosition(int employeeId, int positionId)
        {
            try
            {
                var resp = await _http.PostAsJsonAsync($"/api/Employee/{employeeId}/remove-position", new { positionId });
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to remove employee from position. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to remove employee from position: {errorContent}";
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
                throw new HttpRequestException($"Error removing employee from position: {ex.Message}", ex);
            }
        }
    }
}
