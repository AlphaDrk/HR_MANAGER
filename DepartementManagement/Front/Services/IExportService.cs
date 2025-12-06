namespace BlazorApp2.Services
{
    public interface IExportService
    {
        Task<string> ExportToCsv<T>(IEnumerable<T> data, string fileName);
        Task ExportToPdf<T>(IEnumerable<T> data, string fileName);
    }
}

