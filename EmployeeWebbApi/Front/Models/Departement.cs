using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Models
{
    public class Departement
    {
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Department name must be between 2 and 100 characters")]
        public string DepartmentName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(10000, ErrorMessage = "Photo URL cannot exceed 10000 characters")]
        public string? PhotoUrl { get; set; }

        [StringLength(100)]
        public string? ManagerName { get; set; }

        [Phone]
        [StringLength(30)]
        public string? ContactPhone { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? ContactEmail { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Active";

        public decimal? Budget { get; set; }

        public int EmployeeCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
