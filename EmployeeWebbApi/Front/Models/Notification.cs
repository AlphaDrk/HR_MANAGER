using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Models
{
    public class Notification
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(2000)]
        public string Message { get; set; } = string.Empty;
        
        public DateTime Date { get; set; } = DateTime.UtcNow;
        
        public bool IsRead { get; set; } = false;
        
        public int? EmployeeId { get; set; }
        
        public string? EmployeeName { get; set; }
        
        [StringLength(50)]
        public string Type { get; set; } = "Info";
        
        [StringLength(50)]
        public string Priority { get; set; } = "Normal";
        
        [StringLength(100)]
        public string? Category { get; set; }
        
        [StringLength(500)]
        public string? ActionUrl { get; set; }
        
        [StringLength(100)]
        public string? ActionText { get; set; }
        
        public DateTime? ReadAt { get; set; }
        
        public DateTime? ExpiresAt { get; set; }
        
        [StringLength(100)]
        public string? SentBy { get; set; }
        
        [StringLength(50)]
        public string DeliveryMethod { get; set; } = "InApp";
        
        public bool IsDismissible { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
        
        public TimeSpan? TimeAgo => DateTime.UtcNow - Date;
    }
}

