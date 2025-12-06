using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Services
{
    public interface IUserManagementService
    {
        Task<List<UserDTO>> GetAllUsers();
        Task<UserDTO?> GetUserById(string id);
        Task<bool> CreateUser(CreateUserDTO dto);
        Task<bool> ChangeUserRole(string userId, string newRole);
        Task<bool> ChangePassword(string userId, string currentPassword, string newPassword);
        Task<bool> DeleteUser(string userId);
        Task<bool> ToggleUserStatus(string userId);
        Task<List<RoleDTO>> GetAllRoles();
        Task<RolePermissionsDTO?> GetRolePermissions(string roleName);
        Task<PendingUsersResponse?> GetPendingUsers();
        Task<(bool success, string? message)> ApproveUser(string userId);
        Task<(bool success, string? message)> RejectUser(string userId, string? reason, bool deleteUser);
        Task<UserDTO?> GetUserByUsername(string username);
        Task<bool> UpdateUserProfile(string username, UpdateUserProfileDTO dto);
        Task<(bool success, string? message)> RequestPasswordChangeVerificationCode(string email);
        Task<(bool success, string? message)> ChangePasswordWithVerificationCode(string email, string verificationCode, string newPassword);
        Task<(bool success, string? message)> ForgotPassword(string email);
        Task<(bool success, string? message)> ResetPassword(string email, string token, string newPassword);
    }

    public class UpdateUserProfileDTO
    {
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? PhotoUrl { get; set; }
    }

    public class UserDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public List<string> Roles { get; set; } = new();
        public DateTime? CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsApproved { get; set; }
    }

    public class CreateUserDTO
    {
        [Required(ErrorMessage = "Username is required")]
        [MinLength(3, ErrorMessage = "Username must be at least 3 characters")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } = "User";
    }

    public class RoleDTO
    {
        public string Name { get; set; } = string.Empty;
        public int UserCount { get; set; }
    }

    public class RolePermissionsDTO
    {
        public string Role { get; set; } = string.Empty;
        public List<string> Permissions { get; set; } = new();
    }

    public class PendingUsersResponse
    {
        public List<UserDTO> PendingUsers { get; set; } = new();
        public int Count { get; set; }
    }
}
