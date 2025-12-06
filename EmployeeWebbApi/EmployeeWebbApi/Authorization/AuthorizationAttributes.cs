using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace EmployeeWebbApi.Authorization
{
    /// <summary>
    /// Attribute to require authentication for an endpoint
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthRequiredAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedObjectResult(new 
                { 
                    message = "Authentication required",
                    code = "AUTH_REQUIRED"
                });
            }
        }
    }

    /// <summary>
    /// Attribute to require specific roles
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class RoleRequiredAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        public RoleRequiredAttribute(params string[] roles)
        {
            _roles = roles ?? throw new ArgumentNullException(nameof(roles));
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedObjectResult(new 
                { 
                    message = "Authentication required",
                    code = "AUTH_REQUIRED"
                });
                return;
            }

            var userRoles = user.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();

            if (!_roles.Any(role => userRoles.Contains(role)))
            {
                context.Result = new ObjectResult(new 
                { 
                    message = "Insufficient permissions",
                    code = "INSUFFICIENT_PERMISSIONS",
                    requiredRoles = _roles
                })
                {
                    StatusCode = 403
                };
            }
        }
    }

    /// <summary>
    /// Attribute to require ownership of a resource or specific roles
    /// Usage: Apply to controller action and implement IOwnershipValidator in the controller
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class OwnershipOrRoleRequiredAttribute : Attribute, IAsyncActionFilter
    {
        private readonly string _ownerIdParameterName;
        private readonly string[] _allowedRoles;

        public OwnershipOrRoleRequiredAttribute(string ownerIdParameterName, params string[] allowedRoles)
        {
            _ownerIdParameterName = ownerIdParameterName ?? throw new ArgumentNullException(nameof(ownerIdParameterName));
            _allowedRoles = allowedRoles ?? new string[0];
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var user = context.HttpContext.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedObjectResult(new 
                { 
                    message = "Authentication required",
                    code = "AUTH_REQUIRED"
                });
                return;
            }

            var currentUserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
            {
                context.Result = new UnauthorizedObjectResult(new 
                { 
                    message = "Invalid user token",
                    code = "INVALID_TOKEN"
                });
                return;
            }

            // Check if user has allowed role
            var userRoles = user.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();

            if (_allowedRoles.Any(role => userRoles.Contains(role)))
            {
                // User has elevated role, allow access
                await next();
                return;
            }

            // Check ownership
            string? resourceOwnerId = null;

            // Try to get from route parameters
            if (context.RouteData.Values.TryGetValue(_ownerIdParameterName, out var routeValue))
            {
                resourceOwnerId = routeValue?.ToString();
            }
            // Try to get from action parameters
            else if (context.ActionArguments.TryGetValue(_ownerIdParameterName, out var actionValue))
            {
                resourceOwnerId = actionValue?.ToString();
            }

            if (string.IsNullOrEmpty(resourceOwnerId))
            {
                context.Result = new BadRequestObjectResult(new 
                { 
                    message = "Resource owner identification is missing",
                    code = "MISSING_OWNER_ID"
                });
                return;
            }

            if (resourceOwnerId == currentUserId)
            {
                // User owns the resource
                await next();
                return;
            }

            // Neither ownership nor role requirement met
            context.Result = new ObjectResult(new 
            { 
                message = "You do not have permission to access this resource",
                code = "ACCESS_DENIED"
            })
            {
                StatusCode = 403
            };
        }
    }

    /// <summary>
    /// Attribute to require specific permissions
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class PermissionRequiredAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _permissions;

        public PermissionRequiredAttribute(params string[] permissions)
        {
            _permissions = permissions ?? throw new ArgumentNullException(nameof(permissions));
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedObjectResult(new 
                { 
                    message = "Authentication required",
                    code = "AUTH_REQUIRED"
                });
                return;
            }

            var userPermissions = user.Claims
                .Where(c => c.Type == "Permission")
                .Select(c => c.Value)
                .ToList();

            // Check if user has ANY of the required permissions
            var hasPermission = _permissions.Any(p => userPermissions.Contains(p));
            
            if (!hasPermission)
            {
                context.Result = new ObjectResult(new 
                { 
                    message = "Insufficient permissions",
                    code = "INSUFFICIENT_PERMISSIONS",
                    requiredPermissions = _permissions,
                    userPermissions = userPermissions
                })
                {
                    StatusCode = 403
                };
            }
        }
    }
}
