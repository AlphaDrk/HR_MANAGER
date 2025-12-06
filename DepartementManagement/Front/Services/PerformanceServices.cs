using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class PerformanceServices : IPerformanceServices
    {
        private readonly HttpClient _http;
        public PerformanceServices(HttpClient http) { _http = http; }

        public async Task<PerformanceEvaluation> CreateEvaluation(PerformanceEvaluation ev)
        {
            var resp = await _http.PostAsJsonAsync("/api/PerformanceEvaluations", ev);
            resp.EnsureSuccessStatusCode();
            var r = await resp.Content.ReadFromJsonAsync<PerformanceEvaluation>();
            return r ?? throw new Exception("Failed to deserialize created evaluation");
        }

        public async Task<bool> UpdateEvaluation(int id, PerformanceEvaluation ev)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync($"/api/PerformanceEvaluations/{id}", ev);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update evaluation #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to update evaluation #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error updating evaluation #{id}: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteEvaluation(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/PerformanceEvaluations/{id}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to delete evaluation #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to delete evaluation #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error deleting evaluation #{id}: {ex.Message}", ex);
            }
        }

        public async Task<PerformanceEvaluation> GetEvaluation(int id)
        {
            var resp = await _http.GetFromJsonAsync<PerformanceEvaluation>(string.Format("/api/PerformanceEvaluations/{0}", id));
            if (resp == null) throw new Exception("Evaluation not found");
            return resp;
        }

        public async Task<List<PerformanceEvaluation>> GetEvaluations()
        {
            var list = await _http.GetFromJsonAsync<List<PerformanceEvaluation>>("/api/PerformanceEvaluations");
            return list ?? new List<PerformanceEvaluation>();
        }
    }
}
