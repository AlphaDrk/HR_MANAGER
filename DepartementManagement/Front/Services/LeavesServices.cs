using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class LeavesServices : ILeavesServices
    {
        private readonly HttpClient _http;
        public LeavesServices(HttpClient http) { _http = http; }

        public async Task<Leave> CreateLeave(Leave l)
        {
            var resp = await _http.PostAsJsonAsync("/api/Leaves", l);
            resp.EnsureSuccessStatusCode();
            var r = await resp.Content.ReadFromJsonAsync<Leave>();
            return r ?? throw new Exception("Failed to deserialize created leave");
        }

        public async Task<bool> UpdateLeave(int id, Leave l)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync($"/api/Leaves/{id}", l);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update leave #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to update leave #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error updating leave #{id}: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteLeave(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Leaves/{id}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to delete leave #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to delete leave #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error deleting leave #{id}: {ex.Message}", ex);
            }
        }

        public async Task<Leave> GetLeave(int id)
        {
            var resp = await _http.GetFromJsonAsync<Leave>(string.Format("/api/Leaves/{0}", id));
            if (resp == null) throw new Exception("Leave not found");
            return resp;
        }

        public async Task<List<Leave>> GetLeaves()
        {
            var list = await _http.GetFromJsonAsync<List<Leave>>("/api/Leaves");
            return list ?? new List<Leave>();
        }

        public async Task<bool> ApproveLeave(int id, string status, string? comments = null)
        {
            try
            {
                var approvalDto = new { Status = status, Comments = comments };
                var resp = await _http.PutAsJsonAsync($"/api/Leaves/{id}/approve", approvalDto);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to approve leave #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to approve leave #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error approving leave #{id}: {ex.Message}", ex);
            }
        }
    }
}
