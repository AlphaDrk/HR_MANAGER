using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public DateTime? BirthDate { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime HireDate { get; set; } = DateTime.Now;

        public string? EmergencyContact { get; set; }

        public string? EmergencyPhone { get; set; }

        // Additional professional fields
        [StringLength(10000, ErrorMessage = "Photo URL cannot exceed 10000 characters")]
        public string? PhotoUrl { get; set; }

        public string? JobTitle { get; set; }

        public string Status { get; set; } = "Active"; // Active, Inactive, On Leave, Terminated

        public decimal? Salary { get; set; }

        public string? EmploymentType { get; set; } // Full-time, Part-time, Contract, Intern

        public int? ManagerId { get; set; }

        public DateTime? TerminationDate { get; set; }

        public string? Notes { get; set; }

        public string? Nationality { get; set; }

        public string? MaritalStatus { get; set; }

        public string? SocialSecurityNumber { get; set; }

        public string? TaxId { get; set; }

        // Bank information
        public string? BankName { get; set; }

        public string? BankAccountNumber { get; set; }

        // Education
        public string? HighestDegree { get; set; }

        public string? University { get; set; }

        // Skills and certifications
        public string? Skills { get; set; }

        public string? Certifications { get; set; }

        // Foreign key
        public int DepartmentId { get; set; }

        public int? PositionId { get; set; }

        // Computed properties
        public string FullName => $"{FirstName} {LastName}";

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
