using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesClasses.Models
{
    public class Contract
    {
        [Key]
        public int ContractId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee? Employee { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        [Required]
        [MaxLength(50)]
        public string ContractType { get; set; } = "CDI"; // CDI, CDD, Interim, Freelance, Internship

        [MaxLength(2000)]
        public string? ContractDetails { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(500)]
        public string? DocumentPath { get; set; }

        [MaxLength(100)]
        public string? SignedBy { get; set; }

        public DateTime? SignedDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active"; // Draft, Active, Expired, Terminated, Renewed

        public int WorkHoursPerWeek { get; set; } = 40;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? BonusAmount { get; set; }

        [MaxLength(500)]
        public string? Benefits { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}