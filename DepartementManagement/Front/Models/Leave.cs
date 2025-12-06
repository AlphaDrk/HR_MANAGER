using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Models
{
    public class Leave
    {
        public int LeaveId { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        [Required]
        [StringLength(50)]
        public string LeaveType { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";
        
        [StringLength(1000)]
        public string? Reason { get; set; }
        
        [StringLength(1000)]
        public string? Comments { get; set; }
        
        [Required]
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? ApprovalDate { get; set; }
        
        [StringLength(100)]
        public string? ApprovedBy { get; set; }
        
        [StringLength(100)]
        public string? RejectedBy { get; set; }
        
        public DateTime? RejectionDate { get; set; }
        
        [StringLength(500)]
        public string? RejectionReason { get; set; }
        
        public int TotalDays => (int)(EndDate.Date - StartDate.Date).TotalDays + 1;
        
        [StringLength(500)]
        public string? AttachmentPath { get; set; }
        
        public bool IsHalfDay { get; set; } = false;
        
        [StringLength(20)]
        public string? HalfDayPeriod { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
