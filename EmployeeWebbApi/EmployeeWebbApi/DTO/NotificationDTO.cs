using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class NotificationDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        
        /// <summary>
        /// Delivery method: "InApp", "Email", "SMS", "All"
        /// </summary>
        [StringLength(50)]
        public string DeliveryMethod { get; set; } = "InApp";
        
        [StringLength(50)]
        public string Type { get; set; } = "Info";
        
        [StringLength(50)]
        public string Priority { get; set; } = "Normal";
        
        [StringLength(100)]
        public string? Category { get; set; }
        
        [StringLength(500)]
        public string? ActionUrl { get; set; }
        
        public DateTime? ExpiresAt { get; set; }
    }

    public class CreateNotificationDTO
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Message { get; set; } = string.Empty;
        
        /// <summary>
        /// Recipient employee ID. Null/0 means send to all employees (broadcast).
        /// Specific positive value means send to that employee only.
        /// </summary>
        public int? EmployeeId { get; set; }
        
        /// <summary>
        /// Delivery method: "InApp", "Email", "SMS", "All"
        /// Controls how the notification is delivered
        /// </summary>
        [StringLength(50)]
        public string DeliveryMethod { get; set; } = "InApp";
        
        // Additional optional fields
        [StringLength(50)]
        public string? Type { get; set; } = "Info";
        
        [StringLength(50)]
        public string? Priority { get; set; } = "Normal";
        
        [StringLength(100)]
        public string? Category { get; set; }
        
        [StringLength(500)]
        public string? ActionUrl { get; set; }
        
        public DateTime? ExpiresAt { get; set; }
    }
}

