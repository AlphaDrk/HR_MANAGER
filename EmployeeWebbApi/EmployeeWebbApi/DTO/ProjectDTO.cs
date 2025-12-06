using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class ProjectDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public string Status { get; set; } = "En cours";
        public decimal? Budget { get; set; }
        public decimal? ActualCost { get; set; }
        public string? ProjectManager { get; set; }
        public string? Client { get; set; }
        public int CompletionPercentage { get; set; } = 0;
        public string Priority { get; set; } = "Medium";
        public string? Category { get; set; }
        public string? Tags { get; set; }
        public string? Deliverables { get; set; }
        public string? RisksAndIssues { get; set; }
        public string? PhotoUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int TeamSize { get; set; }
        public bool IsOverdue { get; set; }
        public List<EmployeeProjectDTO> Employees { get; set; } = new();
    }

    public class EmployeeProjectDTO
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public string Role { get; set; } = "Membre";
        public DateTime AssignedDate { get; set; }
        public DateTime? RemovedDate { get; set; }
        public int AllocationPercentage { get; set; } = 100;
        public string? Responsibilities { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class CreateProjectDTO
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "En cours";
        public decimal? Budget { get; set; }
        public decimal? ActualCost { get; set; }
        [StringLength(100)]
        public string? ProjectManager { get; set; }
        [StringLength(100)]
        public string? Client { get; set; }
        [Range(0, 100)]
        public int CompletionPercentage { get; set; } = 0;
        [StringLength(50)]
        public string Priority { get; set; } = "Medium";
        [StringLength(100)]
        public string? Category { get; set; }
        [StringLength(500)]
        public string? Tags { get; set; }
        [StringLength(500)]
        public string? Deliverables { get; set; }
        [StringLength(500)]
        public string? RisksAndIssues { get; set; }
        [StringLength(2000)]
        public string? PhotoUrl { get; set; }
    }

    public class AssignEmployeeDTO
    {
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        [StringLength(100)]
        public string Role { get; set; } = "Membre";
        [Range(0, 100)]
        public int AllocationPercentage { get; set; } = 100;
        [StringLength(500)]
        public string? Responsibilities { get; set; }
    }
}

