using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Models
{
    public class Position
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public decimal BaseSalary { get; set; }
        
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
        
        public int EmployeeCount { get; set; } = 0;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

