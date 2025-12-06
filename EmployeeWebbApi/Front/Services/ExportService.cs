using System.Text;
using Microsoft.JSInterop;

namespace BlazorApp2.Services
{
    public class ExportService : IExportService
    {
        private readonly IJSRuntime _jsRuntime;

        public ExportService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task<string> ExportToCsv<T>(IEnumerable<T> data, string fileName)
        {
            var csv = new StringBuilder();
            var properties = typeof(T).GetProperties();

            // Header
            csv.AppendLine(string.Join(",", properties.Select(p => p.Name)));

            // Data rows
            foreach (var item in data)
            {
                var values = properties.Select(p =>
                {
                    var value = p.GetValue(item);
                    if (value == null) return string.Empty;
                    var str = value.ToString() ?? string.Empty;
                    // Escape commas and quotes
                    if (str.Contains(',') || str.Contains('"') || str.Contains('\n'))
                    {
                        str = $"\"{str.Replace("\"", "\"\"")}\"";
                    }
                    return str;
                });
                csv.AppendLine(string.Join(",", values));
            }

            var csvContent = csv.ToString();
            var bytes = Encoding.UTF8.GetBytes(csvContent);
            var base64 = Convert.ToBase64String(bytes);

            await _jsRuntime.InvokeVoidAsync("downloadFile", fileName, base64, "text/csv");
            return csvContent;
        }

        public async Task ExportToPdf<T>(IEnumerable<T> data, string fileName)
        {
            // PDF export would require a library like jsPDF or call backend API
            // For now, we'll use a simple HTML table approach
            var html = GenerateHtmlTable(data);
            await _jsRuntime.InvokeVoidAsync("printOrSaveHtml", html, fileName);
        }

        private string GenerateHtmlTable<T>(IEnumerable<T> data)
        {
            var sb = new StringBuilder();
            var properties = typeof(T).GetProperties();

            sb.AppendLine("<table border='1' style='border-collapse: collapse; width: 100%;'>");
            sb.AppendLine("<thead><tr>");
            foreach (var prop in properties)
            {
                sb.AppendLine($"<th style='padding: 8px; background-color: #1e293b; color: white;'>{prop.Name}</th>");
            }
            sb.AppendLine("</tr></thead><tbody>");

            foreach (var item in data)
            {
                sb.AppendLine("<tr>");
                foreach (var prop in properties)
                {
                    var value = prop.GetValue(item)?.ToString() ?? string.Empty;
                    sb.AppendLine($"<td style='padding: 8px;'>{value}</td>");
                }
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table>");
            return sb.ToString();
        }
    }
}

