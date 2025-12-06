using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class PositionServices : IPositionServices
    {
        private readonly HttpClient _http;
        public PositionServices(HttpClient http) { _http = http; }

        public async Task<Position> CreatePosition(Position p)
        {
            var resp = await _http.PostAsJsonAsync("/api/Positions", p);
            resp.EnsureSuccessStatusCode();
            var r = await resp.Content.ReadFromJsonAsync<Position>();
            return r ?? throw new Exception("Failed to deserialize created position");
        }

        public async Task<bool> UpdatePosition(int id, Position p)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync($"/api/Positions/{id}", p);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update position #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to update position #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error updating position #{id}: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeletePosition(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Positions/{id}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to delete position #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to delete position #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error deleting position #{id}: {ex.Message}", ex);
            }
        }

        public async Task<Position> GetPosition(int id)
        {
            var resp = await _http.GetFromJsonAsync<Position>($"/api/Positions/{id}");
            if (resp == null) throw new Exception("Position not found");
            return resp;
        }

        public async Task<List<Position>> GetPositions()
        {
            var list = await _http.GetFromJsonAsync<List<Position>>("/api/Positions");
            return list ?? new List<Position>();
        }
    }
}

