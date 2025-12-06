using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Models
{
    public class Payroll
    {
        public int Id { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        
        public string? EmployeeName { get; set; }
        
        [Required]
        public DateTime PayDate { get; set; }
        
        [Required]
        [StringLength(50)]
        public string PayPeriod { get; set; } = string.Empty;
        
        [Required]
        public decimal BasicSalary { get; set; }
        
        public decimal Bonus { get; set; } = 0;
        
        public decimal Overtime { get; set; } = 0;
        
        public decimal Allowances { get; set; } = 0;
        
        public decimal Deductions { get; set; } = 0;
        
        public decimal TaxDeduction { get; set; } = 0;
        
        public decimal SocialSecurityDeduction { get; set; } = 0;
        
        public decimal GrossSalary => BasicSalary + Bonus + Overtime + Allowances;
        
        public decimal TotalDeductions => Deductions + TaxDeduction + SocialSecurityDeduction;
        
        public decimal NetSalary => GrossSalary - TotalDeductions;
        
        [StringLength(50)]
        public string Status { get; set; } = "Pending";
        
        [StringLength(100)]
        public string? PaymentMethod { get; set; }
        
        [StringLength(100)]
        public string? TransactionReference { get; set; }
        
        public DateTime? ProcessedDate { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

