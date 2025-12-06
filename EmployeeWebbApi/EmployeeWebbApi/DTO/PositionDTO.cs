using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class PositionDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public string Level { get; set; } = "Junior";
        public string? Department { get; set; }
        public string Status { get; set; } = "Active";
        public int OpenPositions { get; set; } = 0;
        public string? RequiredSkills { get; set; }
        public string? Responsibilities { get; set; }
        public int YearsOfExperience { get; set; } = 0;
        public int EmployeeCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreatePositionDTO
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
        [Required]
        [Range(0, double.MaxValue)]
        public decimal BaseSalary { get; set; }
        [Range(0, double.MaxValue)]
        public decimal? MaxSalary { get; set; }
        [StringLength(50)]
        public string Level { get; set; } = "Junior";
        [StringLength(100)]
        public string? Department { get; set; }
        [StringLength(50)]
        public string Status { get; set; } = "Active";
        public int OpenPositions { get; set; } = 0;
        [StringLength(1000)]
        public string? RequiredSkills { get; set; }
        [StringLength(500)]
        public string? Responsibilities { get; set; }
        public int YearsOfExperience { get; set; } = 0;
    }
}

