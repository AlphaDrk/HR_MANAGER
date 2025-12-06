using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class ContractServices : IContractServices
    {
        private readonly HttpClient _http;
        public ContractServices(HttpClient http) { _http = http; }

        public async Task<Contract> CreateContract(Contract c)
        {
            var resp = await _http.PostAsJsonAsync("/api/Contracts", c);
            resp.EnsureSuccessStatusCode();
            var r = await resp.Content.ReadFromJsonAsync<Contract>();
            return r ?? throw new Exception("Failed to deserialize created contract");
        }

        public async Task<bool> UpdateContract(int id, Contract c)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync($"/api/Contracts/{id}", c);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update contract #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to update contract #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error updating contract #{id}: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteContract(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Contracts/{id}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to delete contract #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to delete contract #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error deleting contract #{id}: {ex.Message}", ex);
            }
        }

        public async Task<Contract> GetContract(int id)
        {
            var resp = await _http.GetFromJsonAsync<Contract>(string.Format("/api/Contracts/{0}", id));
            if (resp == null) throw new Exception("Contract not found");
            return resp;
        }

        public async Task<List<Contract>> GetContracts()
        {
            var list = await _http.GetFromJsonAsync<List<Contract>>("/api/Contracts");
            return list ?? new List<Contract>();
        }

        public async Task<bool> SendContractByEmail(int contractId)
        {
            try
            {
                var resp = await _http.PostAsync($"/api/Contracts/{contractId}/send-email", null);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to send contract email. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to send contract email: {errorContent}";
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
                throw new HttpRequestException($"Error sending contract email: {ex.Message}", ex);
            }
        }
    }
}
