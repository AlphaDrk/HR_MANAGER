using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace EmployeeWebbApi.Authorization
{
    /// <summary>
    /// Permission-based authorization requirement
    /// </summary>
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }

        public PermissionRequirement(string permission)
        {
            Permission = permission;
        }
    }

    /// <summary>
    /// Handler for permission-based authorization
    /// </summary>
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            // Admin has all permissions
            if (context.User.IsInRole(Roles.Admin))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Check if user has the specific permission claim
            if (context.User.HasClaim(c => c.Type == "Permission" && c.Value == requirement.Permission))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Resource-based authorization requirement (e.g., user can only view their own data)
    /// </summary>
    public class ResourceOwnerRequirement : IAuthorizationRequirement
    {
    }

    /// <summary>
    /// Handler for resource ownership authorization
    /// </summary>
    public class ResourceOwnerAuthorizationHandler : AuthorizationHandler<ResourceOwnerRequirement, string>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            ResourceOwnerRequirement requirement,
            string resourceOwnerId)
        {
            // Admin and Manager can access any resource
            if (context.User.IsInRole(Roles.Admin) || context.User.IsInRole(Roles.Manager))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Check if user owns the resource
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == resourceOwnerId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
