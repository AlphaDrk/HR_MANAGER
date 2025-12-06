using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class DocumentDTO
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string Type { get; set; } = "Contrat";
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    public class CreateDocumentDTO
    {
        [Required]
        public string FileName { get; set; } = string.Empty;
        [Required]
        public string FilePath { get; set; } = string.Empty;
        [Required]
        public string Type { get; set; } = "Contrat";
        [Required]
        public int EmployeeId { get; set; }
    }
}

