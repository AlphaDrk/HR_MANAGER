using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class LeaveDTO
    {
        public int LeaveId { get; set; }
        
        public int EmployeeId { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        [Required]
        public string LeaveType { get; set; } = string.Empty;
        
        public string Status { get; set; } = "Pending";
        
        public string? Reason { get; set; }
        
        public string? Comments { get; set; }
        
        public DateTime RequestDate { get; set; }
        
        public DateTime? ApprovalDate { get; set; }
        
        public string? ApprovedBy { get; set; }
        
        // Additional properties for display
        public string? EmployeeName { get; set; }
    }

    public class CreateLeaveDTO
    {
        [Required]
        public int EmployeeId { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        [Required]
        public string LeaveType { get; set; } = string.Empty;
        
        public string? Reason { get; set; }
    }

    public class UpdateLeaveDTO
    {
        public string? Status { get; set; }
        public string? Comments { get; set; }
        public string? ApprovedBy { get; set; }
    }

    public class LeaveApprovalDTO
    {
        [Required]
        public string Status { get; set; } = string.Empty;
        public string? Comments { get; set; }
    }
}