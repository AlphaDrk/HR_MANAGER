using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly HttpClient _http;

        public UserManagementService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<UserDTO>> GetAllUsers()
        {
            var users = await _http.GetFromJsonAsync<List<UserDTO>>("/api/Account/users");
            return users ?? new List<UserDTO>();
        }

        public async Task<UserDTO?> GetUserById(string id)
        {
            return await _http.GetFromJsonAsync<UserDTO>($"/api/Account/users/{id}");
        }

        public async Task<bool> CreateUser(CreateUserDTO dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/api/Account/users", dto);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(error)
                        ? $"Failed to create user. Status: {(int)response.StatusCode} {response.ReasonPhrase}"
                        : $"Failed to create user: {error}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error creating user: {ex.Message}", ex);
            }
        }

        public async Task<bool> ChangeUserRole(string userId, string newRole)
        {
            try
            {
                var response = await _http.PutAsJsonAsync($"/api/Account/users/{userId}/role", 
                    new { UserId = userId, Role = newRole });
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(error)
                        ? $"Failed to change user role. Status: {(int)response.StatusCode} {response.ReasonPhrase}"
                        : $"Failed to change user role: {error}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error changing user role: {ex.Message}", ex);
            }
        }

        public async Task<bool> ChangePassword(string userId, string currentPassword, string newPassword)
        {
            try
            {
                var response = await _http.PutAsJsonAsync($"/api/Account/users/{userId}/password", 
                    new { UserId = userId, CurrentPassword = currentPassword, NewPassword = newPassword });
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(error)
                        ? $"Failed to change password. Status: {(int)response.StatusCode} {response.ReasonPhrase}"
                        : $"Failed to change password: {error}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error changing password: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteUser(string userId)
        {
            try
            {
                var response = await _http.DeleteAsync($"/api/Account/users/{userId}");
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(error) 
                        ? $"Failed to delete user {userId}. Status: {(int)response.StatusCode} {response.ReasonPhrase}"
                        : $"Failed to delete user {userId}: {error}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error deleting user {userId}: {ex.Message}", ex);
            }
        }

        public async Task<bool> ToggleUserStatus(string userId)
        {
            try
            {
                var response = await _http.PutAsync($"/api/Account/users/{userId}/toggle-status", null);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(error)
                        ? $"Failed to toggle user status for {userId}. Status: {(int)response.StatusCode} {response.ReasonPhrase}"
                        : $"Failed to toggle user status for {userId}: {error}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error toggling user status for {userId}: {ex.Message}", ex);
            }
        }

        public async Task<List<RoleDTO>> GetAllRoles()
        {
            var roles = await _http.GetFromJsonAsync<List<RoleDTO>>("/api/Account/roles");
            return roles ?? new List<RoleDTO>();
        }

        public async Task<RolePermissionsDTO?> GetRolePermissions(string roleName)
        {
            return await _http.GetFromJsonAsync<RolePermissionsDTO>($"/api/Account/roles/{roleName}/permissions");
        }

        public async Task<PendingUsersResponse?> GetPendingUsers()
        {
            return await _http.GetFromJsonAsync<PendingUsersResponse>("/api/Account/admin/pending-users");
        }

        public async Task<(bool success, string? message)> ApproveUser(string userId)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/api/Account/admin/approve-user", 
                    new { UserId = userId });
                
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<GenericResponse>();
                    return (true, result?.Message ?? "User approved successfully");
                }
                else
                {
                    var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    return (false, error?.Message ?? "Failed to approve user");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool success, string? message)> RejectUser(string userId, string? reason, bool deleteUser)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/api/Account/admin/reject-user", 
                    new { UserId = userId, Reason = reason, DeleteUser = deleteUser });
                
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<GenericResponse>();
                    return (true, result?.Message ?? "User rejected successfully");
                }
                else
                {
                    var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    return (false, error?.Message ?? "Failed to reject user");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<UserDTO?> GetUserByUsername(string username)
        {
            try
            {
                var user = await _http.GetFromJsonAsync<UserDTO>($"/api/Account/users/username/{username}");
                return user;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error getting user by username {username}: {ex.Message}", ex);
            }
        }

        public async Task<bool> UpdateUserProfile(string username, UpdateUserProfileDTO dto)
        {
            try
            {
                var response = await _http.PutAsJsonAsync($"/api/Account/users/username/{username}/profile", dto);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to update user profile. Status: {(int)response.StatusCode} {response.ReasonPhrase}"
                        : $"Failed to update user profile: {errorContent}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error updating user profile: {ex.Message}", ex);
            }
        }

        private class GenericResponse
        {
            public string? Message { get; set; }
        }

        public async Task<(bool success, string? message)> RequestPasswordChangeVerificationCode(string email)
        {
            try
            {
                // This would call a backend endpoint to send verification code
                // For now, we'll use the forgot password endpoint as a workaround
                var response = await _http.PostAsJsonAsync("/api/Account/forgot-password", new { Email = email });
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<GenericResponse>();
                    return (true, result?.Message ?? "Verification code sent to your email");
                }
                else
                {
                    var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    return (false, error?.Message ?? "Failed to send verification code");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool success, string? message)> ChangePasswordWithVerificationCode(string email, string verificationCode, string newPassword)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/api/Account/reset-password", 
                    new { Email = email, Token = verificationCode, NewPassword = newPassword });
                
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<GenericResponse>();
                    return (true, result?.Message ?? "Password changed successfully");
                }
                else
                {
                    var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    return (false, error?.Message ?? "Failed to change password");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool success, string? message)> ForgotPassword(string email)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/api/Account/forgot-password", new { Email = email });
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<GenericResponse>();
                    return (true, result?.Message ?? "Password reset link sent to your email");
                }
                else
                {
                    var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    return (false, error?.Message ?? "Failed to send password reset link");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool success, string? message)> ResetPassword(string email, string token, string newPassword)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/api/Account/reset-password", 
                    new { Email = email, Token = token, NewPassword = newPassword });
                
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<GenericResponse>();
                    return (true, result?.Message ?? "Password reset successfully");
                }
                else
                {
                    var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    return (false, error?.Message ?? "Failed to reset password");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        private class ErrorResponse
        {
            public string? Message { get; set; }
            public string? Code { get; set; }
        }
    }
}
