using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesClasses.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        [MinLength(2)]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MinLength(2)]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public DateTime? BirthDate { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }

        public string? EmergencyContact { get; set; }

        public string? EmergencyPhone { get; set; }

        // Additional professional fields
        [MaxLength(10000)]
        public string? PhotoUrl { get; set; }

        [MaxLength(100)]
        public string? JobTitle { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active"; // Active, Inactive, On Leave, Terminated

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Salary { get; set; }

        [MaxLength(50)]
        public string? EmploymentType { get; set; } // Full-time, Part-time, Contract, Intern

        public int? ManagerId { get; set; }

        [ForeignKey("ManagerId")]
        public virtual Employee? Manager { get; set; }

        public virtual ICollection<Employee>? Subordinates { get; set; }

        public DateTime? TerminationDate { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        [MaxLength(100)]
        public string? Nationality { get; set; }

        [MaxLength(50)]
        public string? MaritalStatus { get; set; }

        [MaxLength(20)]
        public string? SocialSecurityNumber { get; set; }

        [MaxLength(20)]
        public string? TaxId { get; set; }

        // Bank information
        [MaxLength(100)]
        public string? BankName { get; set; }

        [MaxLength(50)]
        public string? BankAccountNumber { get; set; }

        // Education
        [MaxLength(100)]
        public string? HighestDegree { get; set; }

        [MaxLength(200)]
        public string? University { get; set; }

        // Skills and certifications
        [MaxLength(1000)]
        public string? Skills { get; set; }

        [MaxLength(500)]
        public string? Certifications { get; set; }

        // Soft Delete
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        [MaxLength(100)]
        public string? DeletedBy { get; set; }

        // Foreign key
        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public virtual Department? Department { get; set; }

        // Foreign key for Position
        public int? PositionId { get; set; }

        [ForeignKey("PositionId")]
        public virtual Position? Position { get; set; }

        // Navigation properties for existing entities
        public virtual ICollection<Contract>? Contracts { get; set; }
        public virtual ICollection<Leave>? Leaves { get; set; }
        public virtual ICollection<TrainingParticipant>? TrainingParticipations { get; set; }
        public virtual ICollection<PerformanceEvaluation>? PerformanceEvaluations { get; set; }

        // Navigation properties for new entities
        public virtual ICollection<EmployeeProject>? EmployeeProjects { get; set; }
        public virtual ICollection<Document>? Documents { get; set; }
        public virtual ICollection<Notification>? Notifications { get; set; }
        public virtual ICollection<Payroll>? Payrolls { get; set; }

        // Computed property for full name
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [NotMapped]
        public int? Age
        {
            get
            {
                if (!BirthDate.HasValue) return null;
                var today = DateTime.Today;
                var age = today.Year - BirthDate.Value.Year;
                if (BirthDate.Value.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        [NotMapped]
        public int YearsOfService
        {
            get
            {
                var today = DateTime.Today;
                var years = today.Year - HireDate.Year;
                if (HireDate.Date > today.AddYears(-years)) years--;
                return years;
            }
        }
    }
}
