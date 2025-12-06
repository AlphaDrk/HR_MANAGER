using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesClasses.Models
{
    public class Leave
    {
        [Key]
        public int LeaveId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee? Employee { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string LeaveType { get; set; } = string.Empty; // Annual, Sick, Maternity, Paternity, Unpaid, Bereavement

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Cancelled

        [MaxLength(1000)]
        public string? Reason { get; set; }

        [MaxLength(1000)]
        public string? Comments { get; set; }

        [Required]
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        public DateTime? ApprovalDate { get; set; }

        [MaxLength(100)]
        public string? ApprovedBy { get; set; }

        [MaxLength(100)]
        public string? RejectedBy { get; set; }

        public DateTime? RejectionDate { get; set; }

        [MaxLength(500)]
        public string? RejectionReason { get; set; }

        [NotMapped]
        public int TotalDays
        {
            get
            {
                return (int)(EndDate.Date - StartDate.Date).TotalDays + 1;
            }
        }

        [MaxLength(500)]
        public string? AttachmentPath { get; set; }

        public bool IsHalfDay { get; set; } = false;

        [MaxLength(20)]
        public string? HalfDayPeriod { get; set; } // Morning, Afternoon

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}