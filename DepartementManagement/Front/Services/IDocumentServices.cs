using BlazorApp2.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BlazorApp2.Services
{
    public interface IDocumentServices
    {
        Task<List<Document>> GetDocuments(string? type = null);
        Task<Document> GetDocument(int id);
        Task<List<Document>> GetDocumentsByEmployee(int employeeId);
        Task<Document> CreateDocument(Document document);
        Task<bool> UpdateDocument(int id, Document document);
        Task<bool> DeleteDocument(int id);
        Task<(bool success, string? message)> UploadDocument(IBrowserFile file, int employeeId, string type, string? description = null);
    }
}

