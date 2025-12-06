using System;

namespace BlazorApp2.Services
{
    public class UserState
    {
        public bool IsAuthenticated { get; private set; }
        public string? Username { get; private set; }
        public List<string> Roles { get; private set; } = new();
        public List<string> Permissions { get; private set; } = new();

        public event Action? OnChange;

        public void SetUser(string? username, List<string>? roles = null, List<string>? permissions = null)
        {
            IsAuthenticated = !string.IsNullOrEmpty(username);
            Username = username;
            Roles = roles ?? new List<string>();
            Permissions = permissions ?? new List<string>();
            OnChange?.Invoke();
        }

        public void Clear()
        {
            IsAuthenticated = false;
            Username = null;
            Roles = new List<string>();
            Permissions = new List<string>();
            OnChange?.Invoke();
        }

        public bool HasRole(string role)
        {
            return Roles.Contains(role, StringComparer.OrdinalIgnoreCase);
        }

        public bool HasAnyRole(params string[] roles)
        {
            return roles.Any(role => Roles.Contains(role, StringComparer.OrdinalIgnoreCase));
        }

        public bool HasPermission(string permission)
        {
            // Admin has all permissions
            if (HasRole("Admin")) return true;
            return Permissions.Contains(permission);
        }

        public bool HasAnyPermission(params string[] permissions)
        {
            // Admin has all permissions
            if (HasRole("Admin")) return true;
            return permissions.Any(p => Permissions.Contains(p));
        }

        public bool ArePermissionsLoaded()
        {
            return IsAuthenticated && (Permissions.Count > 0 || HasRole("Admin"));
        }
    }
}
