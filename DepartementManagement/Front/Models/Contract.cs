using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Models
{
    public class Contract
    {
        public int ContractId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        public decimal Salary { get; set; }

        [Required]
        [StringLength(50)]
        public string ContractType { get; set; } = "CDI";

        [StringLength(2000)]
        public string? ContractDetails { get; set; }

        public bool IsActive { get; set; } = true;

        [StringLength(500)]
        public string? DocumentPath { get; set; }

        [StringLength(100)]
        public string? SignedBy { get; set; }

        public DateTime? SignedDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Active";

        public int WorkHoursPerWeek { get; set; } = 40;

        public decimal? BonusAmount { get; set; }

        [StringLength(500)]
        public string? Benefits { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
