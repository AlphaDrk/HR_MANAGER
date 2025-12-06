using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Models
{
    public class Document
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(500)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string FilePath { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Type { get; set; } = "Contrat";
        
        [Required]
        public int EmployeeId { get; set; }
        
        public string? EmployeeName { get; set; }
        
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        [StringLength(100)]
        public string? UploadedBy { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; } = "Active";
        
        public DateTime? ExpiryDate { get; set; }
        
        [StringLength(50)]
        public string? FileExtension { get; set; }
        
        public long FileSize { get; set; } = 0;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(100)]
        public string? Version { get; set; }
        
        public bool IsConfidential { get; set; } = false;
        
        [StringLength(500)]
        public string? Tags { get; set; }
        
        public DateTime? LastAccessedAt { get; set; }
        
        public int AccessCount { get; set; } = 0;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.UtcNow;
        
        public string FileSizeFormatted
        {
            get
            {
                if (FileSize < 1024) return $"{FileSize} B";
                if (FileSize < 1024 * 1024) return $"{FileSize / 1024.0:F2} KB";
                if (FileSize < 1024 * 1024 * 1024) return $"{FileSize / (1024.0 * 1024):F2} MB";
                return $"{FileSize / (1024.0 * 1024 * 1024):F2} GB";
            }
        }
    }
}

