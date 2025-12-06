using BlazorApp2.Models;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Forms;

namespace BlazorApp2.Services
{
    public class DocumentServices : IDocumentServices
    {
        private readonly HttpClient _http;
        public DocumentServices(HttpClient http) { _http = http; }

        public async Task<Document> CreateDocument(Document d)
        {
            var resp = await _http.PostAsJsonAsync("/api/Documents", d);
            resp.EnsureSuccessStatusCode();
            var r = await resp.Content.ReadFromJsonAsync<Document>();
            return r ?? throw new Exception("Failed to deserialize created document");
        }

        public async Task<bool> UpdateDocument(int id, Document d)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync($"/api/Documents/{id}", d);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update document #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to update document #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error updating document #{id}: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteDocument(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Documents/{id}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to delete document #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to delete document #{id}: {errorContent}";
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
                throw new HttpRequestException($"Error deleting document #{id}: {ex.Message}", ex);
            }
        }

        public async Task<Document> GetDocument(int id)
        {
            var resp = await _http.GetFromJsonAsync<Document>($"/api/Documents/{id}");
            if (resp == null) throw new Exception("Document not found");
            return resp;
        }

        public async Task<List<Document>> GetDocuments(string? type = null)
        {
            var url = "/api/Documents";
            if (!string.IsNullOrEmpty(type))
                url += $"?type={Uri.EscapeDataString(type)}";
            
            var list = await _http.GetFromJsonAsync<List<Document>>(url);
            return list ?? new List<Document>();
        }

        public async Task<List<Document>> GetDocumentsByEmployee(int employeeId)
        {
            var list = await _http.GetFromJsonAsync<List<Document>>($"/api/Documents/employee/{employeeId}");
            return list ?? new List<Document>();
        }

        public async Task<(bool success, string? message)> UploadDocument(IBrowserFile file, int employeeId, string type, string? description = null)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                using var fileStream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024); // 10MB
                var streamContent = new StreamContent(fileStream);
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
                content.Add(streamContent, "file", file.Name);
                content.Add(new StringContent(employeeId.ToString()), "employeeId");
                content.Add(new StringContent(type), "type");
                if (!string.IsNullOrEmpty(description))
                {
                    content.Add(new StringContent(description), "description");
                }

                var resp = await _http.PostAsync("/api/Documents/upload", content);
                if (resp.IsSuccessStatusCode)
                {
                    return (true, null);
                }
                else
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    return (false, errorContent);
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}

