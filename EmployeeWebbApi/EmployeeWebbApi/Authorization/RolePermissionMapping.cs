namespace EmployeeWebbApi.Authorization
{
    /// <summary>
    /// Maps roles to their default permissions
    /// </summary>
    public static class RolePermissionMapping
    {
        /// <summary>
        /// Get all permissions for a specific role
        /// </summary>
        public static List<string> GetPermissionsForRole(string role)
        {
            return role switch
            {
                Roles.Admin => GetAdminPermissions(),
                Roles.Manager => GetManagerPermissions(),
                Roles.User => GetUserPermissions(),
                Roles.Employee => GetEmployeePermissions(),
                _ => new List<string>()
            };
        }

        private static List<string> GetAdminPermissions()
        {
            return new List<string>
            {
                // User Management - Full Access
                Permissions.ViewUsers,
                Permissions.CreateUsers,
                Permissions.EditUsers,
                Permissions.DeleteUsers,
                Permissions.ManageRoles,

                // Employee Management - Full Access
                Permissions.ViewAllEmployees,
                Permissions.CreateEmployees,
                Permissions.EditEmployees,
                Permissions.DeleteEmployees,

                // All other full permissions
                Permissions.ViewDepartments,
                Permissions.ManageDepartments,
                Permissions.ViewProjects,
                Permissions.ManageProjects,
                Permissions.ManagePayrolls,
                Permissions.ViewAllPayrolls,
                Permissions.ManageLeaves,
                Permissions.ViewAllLeaves,
                Permissions.ApproveLeaves,
                Permissions.ManageTrainings,
                Permissions.ViewTrainings,
                Permissions.ManageEvaluations,
                Permissions.ViewAllEvaluations,
                Permissions.ManageDocuments,
                Permissions.ViewAllDocuments,
                Permissions.ManagePositions,
                Permissions.ViewPositions,
                Permissions.ManageContracts,
                Permissions.ViewAllContracts,
                Permissions.ManageNotifications,
                Permissions.ViewNotifications,
                Permissions.ViewAnalytics,
                Permissions.ExportData
            };
        }

        private static List<string> GetManagerPermissions()
        {
            return new List<string>
            {
                // Employee Management
                Permissions.ViewAllEmployees,
                Permissions.CreateEmployees,
                Permissions.EditEmployees,

                // Department/Project Management
                Permissions.ViewDepartments,
                Permissions.ManageDepartments,
                Permissions.ViewProjects,
                Permissions.ManageProjects,

                // Leave Management
                Permissions.ViewAllLeaves,
                Permissions.ApproveLeaves,
                Permissions.ManageLeaves,

                // Training Management
                Permissions.ViewTrainings,
                Permissions.ManageTrainings,

                // Performance Management
                Permissions.ViewAllEvaluations,
                Permissions.ManageEvaluations,

                // Payroll - View Only
                Permissions.ViewAllPayrolls,

                // Documents
                Permissions.ViewAllDocuments,
                Permissions.ManageDocuments,

                // Positions
                Permissions.ViewPositions,
                Permissions.ManagePositions,

                // Contracts - View Only
                Permissions.ViewAllContracts,

                // Notifications
                Permissions.ViewNotifications,
                Permissions.ManageNotifications,

                // Analytics
                Permissions.ViewAnalytics,
                Permissions.ExportData
            };
        }

        private static List<string> GetUserPermissions()
        {
            return new List<string>
            {
                // Basic viewing permissions
                Permissions.ViewAllEmployees,
                Permissions.ViewDepartments,
                Permissions.ViewProjects,
                Permissions.ViewTrainings,
                Permissions.ViewPositions,
                Permissions.ViewNotifications,

                // Own data access
                Permissions.ViewOwnEmployee,
                Permissions.ViewOwnPayroll,
                Permissions.ViewOwnLeaves,
                Permissions.ViewOwnEvaluations,
                Permissions.ViewOwnDocuments,
                Permissions.ViewOwnContract
            };
        }

        private static List<string> GetEmployeePermissions()
        {
            return new List<string>
            {
                // Strictly own data only
                Permissions.ViewOwnEmployee,
                Permissions.ViewOwnPayroll,
                Permissions.ViewOwnLeaves,
                Permissions.ViewOwnEvaluations,
                Permissions.ViewOwnDocuments,
                Permissions.ViewOwnContract,

                // Basic view permissions (non-sensitive)
                Permissions.ViewDepartments,
                Permissions.ViewTrainings,
                Permissions.ViewPositions,
                Permissions.ViewNotifications
            };
        }
    }
}
