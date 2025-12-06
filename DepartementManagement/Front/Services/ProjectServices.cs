using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class ProjectServices : IProjectServices
    {
        private readonly HttpClient _http;
        public ProjectServices(HttpClient http) { _http = http; }

        public async Task<Project> CreateProject(Project p)
        {
            var resp = await _http.PostAsJsonAsync("/api/Projects", p);
            resp.EnsureSuccessStatusCode();
            var r = await resp.Content.ReadFromJsonAsync<Project>();
            return r ?? throw new Exception("Failed to deserialize created project");
        }

        public async Task<bool> UpdateProject(int id, Project p)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync($"/api/Projects/{id}", p);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update project #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to update project #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error updating project #{id}: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteProject(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Projects/{id}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to delete project #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to delete project #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error deleting project #{id}: {ex.Message}", ex);
            }
        }

        public async Task<Project> GetProject(int id)
        {
            var resp = await _http.GetFromJsonAsync<Project>($"/api/Projects/{id}");
            if (resp == null) throw new Exception("Project not found");
            return resp;
        }

        public async Task<List<Project>> GetProjects()
        {
            var list = await _http.GetFromJsonAsync<List<Project>>("/api/Projects");
            return list ?? new List<Project>();
        }

        public async Task<bool> AssignEmployee(int projectId, int employeeId, string role, int allocationPercentage = 100, string? responsibilities = null)
        {
            try
            {
                var resp = await _http.PostAsJsonAsync($"/api/Projects/{projectId}/assign", new 
                { 
                    EmployeeId = employeeId, 
                    Role = role,
                    AllocationPercentage = allocationPercentage,
                    Responsibilities = responsibilities
                });
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to assign employee to project. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to assign employee to project: {errorContent}";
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
                throw new HttpRequestException($"Error assigning employee to project: {ex.Message}", ex);
            }
        }

        public async Task<bool> RemoveEmployee(int projectId, int employeeId)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Projects/{projectId}/assign/{employeeId}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to remove employee from project. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to remove employee from project: {errorContent}";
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
                throw new HttpRequestException($"Error removing employee from project: {ex.Message}", ex);
            }
        }
    }
}

