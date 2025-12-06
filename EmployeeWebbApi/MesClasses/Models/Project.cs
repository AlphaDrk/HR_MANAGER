using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesClasses.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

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
        public string Status { get; set; } = "En cours"; // Planifié, En cours, En attente, Terminé, Annulé

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Budget { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ActualCost { get; set; }

        [MaxLength(100)]
        public string? ProjectManager { get; set; }

        [MaxLength(100)]
        public string? Client { get; set; }

        [Range(0, 100)]
        public int CompletionPercentage { get; set; } = 0;

        [MaxLength(50)]
        public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical

        [MaxLength(100)]
        public string? Category { get; set; } // Development, Marketing, Research, Infrastructure

        [MaxLength(500)]
        public string? Tags { get; set; }

        [MaxLength(500)]
        public string? Deliverables { get; set; }

        [MaxLength(500)]
        public string? RisksAndIssues { get; set; }

        [MaxLength(10000)]
        public string? PhotoUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<EmployeeProject> EmployeeProjects { get; set; } = new List<EmployeeProject>();

        [NotMapped]
        public int TeamSize => EmployeeProjects?.Count ?? 0;

        [NotMapped]
        public bool IsOverdue => EndDate.HasValue && EndDate.Value < DateTime.Now && Status != "Terminé";
    }

    public class EmployeeProject
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee? Employee { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [ForeignKey("ProjectId")]
        public virtual Project? Project { get; set; }

        [Required]
        [StringLength(100)]
        public string Role { get; set; } = "Membre"; // Membre, Lead, Manager, Contributor, Reviewer

        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

        public DateTime? RemovedDate { get; set; }

        [Range(0, 100)]
        public int AllocationPercentage { get; set; } = 100; // % of time dedicated to project

        [MaxLength(500)]
        public string? Responsibilities { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

