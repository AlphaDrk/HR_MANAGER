using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesClasses.Models
{
    public class Payroll
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee? Employee { get; set; }

        [Required]
        public DateTime PayDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string PayPeriod { get; set; } = string.Empty; // e.g., "January 2025", "2025-Q1"

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BasicSalary { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Bonus { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Overtime { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Allowances { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Deductions { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxDeduction { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SocialSecurityDeduction { get; set; } = 0;

        [NotMapped]
        public decimal GrossSalary => BasicSalary + Bonus + Overtime + Allowances;

        [NotMapped]
        public decimal TotalDeductions => Deductions + TaxDeduction + SocialSecurityDeduction;

        [NotMapped]
        public decimal NetSalary => GrossSalary - TotalDeductions;

        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Processed, Paid, Failed

        [MaxLength(100)]
        public string? PaymentMethod { get; set; } // Bank Transfer, Check, Cash

        [MaxLength(100)]
        public string? TransactionReference { get; set; }

        public DateTime? ProcessedDate { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

