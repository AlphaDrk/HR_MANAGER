using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class ContractDTO
    {
        public int ContractId { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        public DateTime? EndDate { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }
        
        [Required]
        public string ContractType { get; set; } = "CDI";
        
        public string? ContractDetails { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Additional properties for display
        public string? EmployeeName { get; set; }
    }

    public class CreateContractDTO
    {
        [Required]
        public int EmployeeId { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        public DateTime? EndDate { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }
        
        [Required]
        public string ContractType { get; set; } = "CDI";
        
        public string? ContractDetails { get; set; }
    }

    public class UpdateContractDTO
    {
        public DateTime? EndDate { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? Salary { get; set; }
        
        public string? ContractType { get; set; }
        
        public string? ContractDetails { get; set; }
        
        public bool? IsActive { get; set; }
    }
}