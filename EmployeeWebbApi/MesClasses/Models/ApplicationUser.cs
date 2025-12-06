using Microsoft.AspNetCore.Identity;

namespace MesClasses.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = false; // Default to false - requires activation
        public bool IsApproved { get; set; } = false; // Default to false - requires admin approval
        public string? ActivationToken { get; set; }
        public DateTime? ActivationTokenExpiry { get; set; }
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiry { get; set; }
        public string? PhotoUrl { get; set; }
        
        // Optional: Link to Employee record if this user is an employee
        public int? EmployeeId { get; set; }
    }
}
