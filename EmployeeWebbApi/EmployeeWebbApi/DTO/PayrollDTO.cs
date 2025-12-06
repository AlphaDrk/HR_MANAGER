using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class PayrollDTO
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime PayDate { get; set; }
        public string PayPeriod { get; set; } = string.Empty;
        public decimal BasicSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Overtime { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal TaxDeduction { get; set; }
        public decimal SocialSecurityDeduction { get; set; }
        public decimal GrossSalary { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
        public string Status { get; set; } = "Pending";
        public string? PaymentMethod { get; set; }
        public string? TransactionReference { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public string? Notes { get; set; }
    }

    public class CreatePayrollDTO
    {
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        public DateTime PayDate { get; set; }
        [Required]
        [StringLength(50)]
        public string PayPeriod { get; set; } = string.Empty;
        [Required]
        [Range(0, double.MaxValue)]
        public decimal BasicSalary { get; set; }
        [Range(0, double.MaxValue)]
        public decimal Bonus { get; set; } = 0;
        [Range(0, double.MaxValue)]
        public decimal Overtime { get; set; } = 0;
        [Range(0, double.MaxValue)]
        public decimal Allowances { get; set; } = 0;
        [Range(0, double.MaxValue)]
        public decimal Deductions { get; set; } = 0;
        [Range(0, double.MaxValue)]
        public decimal TaxDeduction { get; set; } = 0;
        [Range(0, double.MaxValue)]
        public decimal SocialSecurityDeduction { get; set; } = 0;
        public string Status { get; set; } = "Pending";
        public string? PaymentMethod { get; set; }
        public string? Notes { get; set; }
    }
}

