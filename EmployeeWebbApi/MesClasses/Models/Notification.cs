using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesClasses.Models
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        [Required]
        public bool IsRead { get; set; } = false;

        public int? EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee? Employee { get; set; }

        [MaxLength(50)]
        public string Type { get; set; } = "Info"; // Info, Warning, Success, Error, Alert

        [MaxLength(50)]
        public string Priority { get; set; } = "Normal"; // Low, Normal, High, Urgent

        [MaxLength(100)]
        public string? Category { get; set; } // Leave, Payroll, Training, Performance, System

        [MaxLength(500)]
        public string? ActionUrl { get; set; }

        [MaxLength(100)]
        public string? ActionText { get; set; }

        public DateTime? ReadAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        [MaxLength(100)]
        public string? SentBy { get; set; }

        [MaxLength(50)]
        public string DeliveryMethod { get; set; } = "InApp"; // InApp, Email, SMS, Push

        public bool IsDismissible { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;

        [NotMapped]
        public TimeSpan? TimeAgo
        {
            get
            {
                return DateTime.UtcNow - Date;
            }
        }
    }
}

