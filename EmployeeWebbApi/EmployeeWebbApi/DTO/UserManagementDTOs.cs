using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class UserDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public DateTime? CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsApproved { get; set; }
    }

    public class ChangePasswordDTO
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [MinLength(6, ErrorMessage = "Current password is required")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(6, ErrorMessage = "New password must be at least 6 characters")]
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ChangeRoleDTO
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;
    }

    public class CreateUserDTO
    {
        [Required]
        [MinLength(3, ErrorMessage = "Username must be at least 3 characters")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "User";
    }

    public class LoginResponseDTO
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
        public string Username { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public List<string> Permissions { get; set; } = new();
    }

    public class ResendActivationDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class ApproveUserDTO
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
    }

    public class RejectUserDTO
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        public string? Reason { get; set; }
        
        public bool DeleteUser { get; set; } = false;
    }

    public class UpdateUserProfileDTO
    {
        [EmailAddress]
        public string? Email { get; set; }
        
        public string? FullName { get; set; }
        
        public string? PhotoUrl { get; set; }
    }
}
