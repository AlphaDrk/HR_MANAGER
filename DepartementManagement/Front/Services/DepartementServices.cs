using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class DepartementServices : IDepartementServices
    {
        private readonly HttpClient httpClient;

        public DepartementServices(HttpClient httpClient) {
            this.httpClient = httpClient;
        }
        public async Task<Departement> CreateDepartement(Departement departement)
        {
            var resp = await httpClient.
                PostAsJsonAsync("/api/Department", departement);
            resp.EnsureSuccessStatusCode();
            var r = await resp.Content.ReadFromJsonAsync<Departement>();
            return r ?? throw new Exception("Failed to deserialize created departement");
        }

        public async Task<bool> DeleteDepartement(int id)
        {
            var resp = await httpClient.DeleteAsync($"/api/Department/{id}");
            if (resp.IsSuccessStatusCode)
                return true;

            // Provide richer errors for UI diagnostics
            var body = await resp.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Failed to delete department #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
        }

        public async Task<Departement> GetDepartement(int id)
        {
            var resp = await httpClient.GetFromJsonAsync<Departement>($"/api/Department/{id}");
            if (resp == null)
                throw new Exception("Departement inexistant");
            return resp;
        }

        public async Task<List<Departement>> GetDepartements()
        {
            var list = await httpClient.GetFromJsonAsync<List<Departement>>("/api/Department");
            return list ?? new List<Departement>();

        }

        public async Task<bool> UpdateDepartement(int id, Departement departement)
        {
            try
            {
                var resp = await httpClient.PutAsJsonAsync($"/api/Department/{id}", departement);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update department #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to update department #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error updating department #{id}: {ex.Message}", ex);
            }
        }
    }
}
