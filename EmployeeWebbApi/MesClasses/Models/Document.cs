using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesClasses.Models
{
    public class Document
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Type { get; set; } = "Contrat"; // Contrat, Certificat, Attestation, CV, ID, Passport, etc.

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee? Employee { get; set; }

        [Required]
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(100)]
        public string? UploadedBy { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active"; // Active, Archived, Expired, Deleted

        public DateTime? ExpiryDate { get; set; }

        [MaxLength(50)]
        public string? FileExtension { get; set; }

        public long FileSize { get; set; } = 0; // in bytes

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Version { get; set; }

        public bool IsConfidential { get; set; } = false;

        [MaxLength(500)]
        public string? Tags { get; set; }

        public DateTime? LastAccessedAt { get; set; }

        public int AccessCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.UtcNow;

        [NotMapped]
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

