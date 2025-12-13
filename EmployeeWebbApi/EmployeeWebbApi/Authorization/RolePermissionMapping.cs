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

        private static List<string> GetEmployeePermissions()
        {
            return new List<string>
            {
                // Own data access (read/write)
                Permissions.ViewOwnEmployee,
                Permissions.EditOwnEmployee,
                Permissions.ViewOwnPayroll,
                Permissions.ViewOwnLeaves,
                Permissions.CreateOwnLeave,
                Permissions.EditOwnLeave,
                Permissions.ViewOwnEvaluations,
                Permissions.ViewOwnDocuments,
                Permissions.ViewOwnContract,

                // Basic view permissions (read-only organizational data)
                Permissions.ViewAllEmployees,
                Permissions.ViewDepartments,
                Permissions.ViewProjects,
                Permissions.ViewTrainings,
                Permissions.RegisterForTraining,
                Permissions.ViewPositions,
                Permissions.ViewNotifications,

                // Analytics - Dashboard access
                Permissions.ViewAnalytics,
                Permissions.ExportData
            };
        }
    }
}
