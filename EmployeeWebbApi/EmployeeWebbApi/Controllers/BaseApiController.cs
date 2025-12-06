using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeeWebbApi.Controllers
{
    /// <summary>
    /// Base controller providing common functionality for authorization and user context
    /// </summary>
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        /// <summary>
        /// Gets the current user's ID from the JWT token
        /// </summary>
        protected string? CurrentUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        /// <summary>
        /// Gets the current user's username
        /// </summary>
        protected string? CurrentUsername => User.FindFirst(ClaimTypes.Name)?.Value 
                                           ?? User.FindFirst("unique_name")?.Value;

        /// <summary>
        /// Gets the current user's email
        /// </summary>
        protected string? CurrentUserEmail => User.FindFirst(ClaimTypes.Email)?.Value;

        /// <summary>
        /// Gets all roles assigned to the current user
        /// </summary>
        protected List<string> CurrentUserRoles => User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        /// <summary>
        /// Gets all permissions assigned to the current user
        /// </summary>
        protected List<string> CurrentUserPermissions => User.Claims
            .Where(c => c.Type == "Permission")
            .Select(c => c.Value)
            .ToList();

        /// <summary>
        /// Checks if the current user has a specific role
        /// </summary>
        protected bool HasRole(string role)
        {
            return CurrentUserRoles.Contains(role);
        }

        /// <summary>
        /// Checks if the current user has any of the specified roles
        /// </summary>
        protected bool HasAnyRole(params string[] roles)
        {
            return roles.Any(role => CurrentUserRoles.Contains(role));
        }

        /// <summary>
        /// Checks if the current user has a specific permission
        /// </summary>
        protected bool HasPermission(string permission)
        {
            return CurrentUserPermissions.Contains(permission);
        }

        /// <summary>
        /// Checks if the current user has any of the specified permissions
        /// </summary>
        protected bool HasAnyPermission(params string[] permissions)
        {
            return permissions.Any(permission => CurrentUserPermissions.Contains(permission));
        }

        /// <summary>
        /// Checks if the current user has all of the specified permissions
        /// </summary>
        protected bool HasAllPermissions(params string[] permissions)
        {
            return permissions.All(permission => CurrentUserPermissions.Contains(permission));
        }

        /// <summary>
        /// Checks if the user is the owner of a resource or has elevated permissions
        /// </summary>
        protected bool IsOwnerOrHasRole(string resourceOwnerId, params string[] allowedRoles)
        {
            // Check if user has any of the allowed roles
            if (HasAnyRole(allowedRoles))
            {
                return true;
            }

            // Check ownership
            return CurrentUserId == resourceOwnerId;
        }

        /// <summary>
        /// Checks if the user can access a resource (ownership or permission)
        /// </summary>
        protected bool CanAccessResource(string resourceOwnerId, params string[] requiredPermissions)
        {
            // Check if user has required permissions
            if (HasAllPermissions(requiredPermissions))
            {
                return true;
            }

            // Check ownership
            return CurrentUserId == resourceOwnerId;
        }

        /// <summary>
        /// Returns 403 Forbidden with a standard message
        /// </summary>
        protected IActionResult ForbiddenResponse(string message = "You do not have permission to access this resource")
        {
            return StatusCode(403, new 
            { 
                message = message,
                code = "ACCESS_DENIED"
            });
        }

        /// <summary>
        /// Returns 401 Unauthorized with a standard message
        /// </summary>
        protected IActionResult UnauthorizedResponse(string message = "Authentication required")
        {
            return Unauthorized(new 
            { 
                message = message,
                code = "AUTH_REQUIRED"
            });
        }

        /// <summary>
        /// Get current employee ID by resolving username to employee record
        /// Requires IEmployeeRepository to be injected in the derived controller
        /// </summary>
        protected Task<int?> GetCurrentEmployeeIdAsync()
        {
            // Check if employee ID is stored in claims
            var employeeIdClaim = User.FindFirst("EmployeeId")?.Value;
            if (!string.IsNullOrEmpty(employeeIdClaim) && int.TryParse(employeeIdClaim, out var empId))
            {
                return Task.FromResult<int?>(empId);
            }

            // If not in claims, return null (derived controller should handle repository lookup)
            return Task.FromResult<int?>(null);
        }
    }
}
