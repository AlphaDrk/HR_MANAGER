using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace BlazorApp2.Models
{
    public class Project
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(2000)]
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
        
        [StringLength(10000, ErrorMessage = "Photo URL cannot exceed 10000 characters")]
        public string? PhotoUrl { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public List<EmployeeProject> Employees { get; set; } = new();
        
        public int TeamSize => Employees?.Count ?? 0;
        
        public bool IsOverdue => EndDate.HasValue && EndDate.Value < DateTime.Now && Status != "Terminé";
    }

    public class EmployeeProject
    {
        public int Id { get; set; }
        
        public int EmployeeId { get; set; }
        
        public string EmployeeName { get; set; } = string.Empty;
        
        public int ProjectId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Role { get; set; } = "Membre";
        
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? RemovedDate { get; set; }
        
        [Range(0, 100)]
        public int AllocationPercentage { get; set; } = 100;
        
        [StringLength(500)]
        public string? Responsibilities { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

