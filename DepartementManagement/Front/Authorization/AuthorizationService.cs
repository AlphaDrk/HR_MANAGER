using BlazorApp2.Services;

namespace BlazorApp2.Authorization
{
    /// <summary>
    /// Central authorization service for checking user permissions
    /// </summary>
    public class AuthorizationService
    {
        private readonly UserState _userState;

        public AuthorizationService(UserState userState)
        {
            _userState = userState;
        }

        /// <summary>
        /// Check if permissions are loaded
        /// </summary>
        public bool ArePermissionsLoaded()
        {
            return _userState.ArePermissionsLoaded();
        }

        /// <summary>
        /// Check if user has a specific permission
        /// </summary>
        public bool HasPermission(string permission)
        {
            if (!_userState.IsAuthenticated)
                return false;

            var hasIt = _userState.HasPermission(permission);
            
            #if DEBUG
            if (!hasIt && _userState.IsAuthenticated)
            {
                Console.WriteLine($"[AuthService] User lacks permission: {permission}");
                Console.WriteLine($"[AuthService] User has {_userState.Permissions.Count} permissions");
            }
            #endif
            
            return hasIt;
        }

        /// <summary>
        /// Check if user has ANY of the specified permissions
        /// </summary>
        public bool HasAnyPermission(params string[] permissions)
        {
            if (!_userState.IsAuthenticated)
                return false;

            return _userState.HasAnyPermission(permissions);
        }

        /// <summary>
        /// Check if user has ALL of the specified permissions
        /// </summary>
        public bool HasAllPermissions(params string[] permissions)
        {
            if (!_userState.IsAuthenticated)
                return false;

            return permissions.All(p => _userState.HasPermission(p));
        }

        /// <summary>
        /// Check if user has a specific role
        /// </summary>
        public bool HasRole(string role)
        {
            if (!_userState.IsAuthenticated)
                return false;

            return _userState.HasRole(role);
        }

        /// <summary>
        /// Check if user has ANY of the specified roles
        /// </summary>
        public bool HasAnyRole(params string[] roles)
        {
            if (!_userState.IsAuthenticated)
                return false;

            return _userState.HasAnyRole(roles);
        }

        /// <summary>
        /// Check if user is authenticated
        /// </summary>
        public bool IsAuthenticated()
        {
            return _userState.IsAuthenticated;
        }

        /// <summary>
        /// Get current username
        /// </summary>
        public string? GetUsername()
        {
            return _userState.Username;
        }

        /// <summary>
        /// Get user's current roles
        /// </summary>
        public List<string> GetRoles()
        {
            return _userState.Roles;
        }

        /// <summary>
        /// Get user's current permissions
        /// </summary>
        public List<string> GetPermissions()
        {
            return _userState.Permissions;
        }

        /// <summary>
        /// Check if user can view a specific page/route
        /// </summary>
        public bool CanAccessRoute(string route)
        {
            // Map routes to required permissions
            return route switch
            {
                "/" => true, // Dashboard - everyone authenticated

                // Admin routes
                "/admin/users" => HasPermission(Permissions.ViewUsers),
                "/admin/roles" => HasRole(Roles.Admin),

                // Employee management
                "/Employees" => HasPermission(Permissions.ViewAllEmployees),
                "/Employees/Details" => HasAnyPermission(Permissions.ViewAllEmployees, Permissions.ViewOwnEmployee),
                "/Employees/Create" => HasPermission(Permissions.CreateEmployees),
                "/Employees/Edit" => HasPermission(Permissions.EditEmployees),

                // Department management
                "/Departements" => HasPermission(Permissions.ViewDepartments),
                "/Departements/Create" => HasPermission(Permissions.ManageDepartments),
                "/Departements/Edit" => HasPermission(Permissions.ManageDepartments),

                // Position management
                "/Positions" => HasPermission(Permissions.ViewPositions),
                "/Positions/Create" => HasPermission(Permissions.ManagePositions),
                "/Positions/Edit" => HasPermission(Permissions.ManagePositions),

                // Leave management
                "/Leaves" => HasAnyPermission(Permissions.ViewAllLeaves, Permissions.ViewOwnLeaves),
                "/Leaves/Create" => HasAnyPermission(Permissions.ManageLeaves, Permissions.CreateOwnLeave),
                "/Leaves/Edit" => HasAnyPermission(Permissions.ManageLeaves, Permissions.EditOwnLeave),

                // Contract management
                "/Contracts" => HasAnyPermission(Permissions.ViewAllContracts, Permissions.ViewOwnContract),
                "/Contracts/Create" => HasPermission(Permissions.ManageContracts),
                "/Contracts/Edit" => HasPermission(Permissions.ManageContracts),

                // Payroll management
                "/Payrolls" => HasAnyPermission(Permissions.ViewAllPayrolls, Permissions.ViewOwnPayroll),
                "/Payrolls/Create" => HasPermission(Permissions.ManagePayrolls),
                "/Payrolls/Edit" => HasPermission(Permissions.ManagePayrolls),

                // Performance evaluations
                "/Evaluations" => HasAnyPermission(Permissions.ViewAllEvaluations, Permissions.ViewOwnEvaluations),
                "/Evaluations/Create" => HasPermission(Permissions.ManageEvaluations),
                "/Evaluations/Edit" => HasPermission(Permissions.ManageEvaluations),

                // Training management
                "/Trainings" => HasPermission(Permissions.ViewTrainings),
                "/Trainings/Create" => HasPermission(Permissions.ManageTrainings),
                "/Trainings/Edit" => HasPermission(Permissions.ManageTrainings),

                // Project management
                "/Projects" => HasPermission(Permissions.ViewProjects),
                "/Projects/Create" => HasPermission(Permissions.ManageProjects),
                "/Projects/Edit" => HasPermission(Permissions.ManageProjects),

                // Document management
                "/Documents" => HasAnyPermission(Permissions.ViewAllDocuments, Permissions.ViewOwnDocuments),
                "/Documents/Upload" => HasPermission(Permissions.ManageDocuments),

                // Notifications
                "/Notifications" => HasPermission(Permissions.ViewNotifications),

                // Employee self-service
                "/my-profile" => HasPermission(Permissions.ViewOwnEmployee),
                "/my-positions" => HasPermission(Permissions.ViewOwnContract),
                "/my-payrolls" => HasPermission(Permissions.ViewOwnPayroll),
                "/my-trainings" => HasPermission(Permissions.ViewTrainings),

                // Settings
                "/Settings" => true, // Everyone can access settings

                // Default - if not explicitly listed, deny access
                _ => false
            };
        }
    }
}
