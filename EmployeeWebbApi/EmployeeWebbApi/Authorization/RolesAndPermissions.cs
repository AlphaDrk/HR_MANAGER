using Microsoft.AspNetCore.Authorization;

namespace EmployeeWebbApi.Authorization
{
    /// <summary>
    /// Hierarchical role constants for the HR Management System
    /// </summary>
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Manager = "Manager";
        public const string Employee = "Employee";

        /// <summary>
        /// Get all role names
        /// </summary>
        public static string[] All => new[] { Admin, Manager, Employee };

        /// <summary>
        /// Get roles with elevated privileges
        /// </summary>
        public static string[] Elevated => new[] { Admin, Manager };
    }

    /// <summary>
    /// Granular permission constants for fine-grained access control
    /// </summary>
    public static class Permissions
    {
        // User Management
        public const string ViewUsers = "Permissions.Users.View";
        public const string CreateUsers = "Permissions.Users.Create";
        public const string EditUsers = "Permissions.Users.Edit";
        public const string DeleteUsers = "Permissions.Users.Delete";
        public const string ManageRoles = "Permissions.Users.ManageRoles";

        // Employee Management
        public const string ViewAllEmployees = "Permissions.Employees.ViewAll";
        public const string ViewOwnEmployee = "Permissions.Employees.ViewOwn";
        public const string EditOwnEmployee = "Permissions.Employees.EditOwn";
        public const string CreateEmployees = "Permissions.Employees.Create";
        public const string EditEmployees = "Permissions.Employees.Edit";
        public const string DeleteEmployees = "Permissions.Employees.Delete";

        // Department Management
        public const string ViewDepartments = "Permissions.Departments.View";
        public const string ManageDepartments = "Permissions.Departments.Manage";

        // Project Management
        public const string ViewProjects = "Permissions.Projects.View";
        public const string ManageProjects = "Permissions.Projects.Manage";

        // Payroll Management
        public const string ViewAllPayrolls = "Permissions.Payrolls.ViewAll";
        public const string ViewOwnPayroll = "Permissions.Payrolls.ViewOwn";
        public const string ManagePayrolls = "Permissions.Payrolls.Manage";

        // Leave Management
        public const string ViewAllLeaves = "Permissions.Leaves.ViewAll";
        public const string ViewOwnLeaves = "Permissions.Leaves.ViewOwn";
        public const string CreateOwnLeave = "Permissions.Leaves.CreateOwn";
        public const string EditOwnLeave = "Permissions.Leaves.EditOwn";
        public const string ApproveLeaves = "Permissions.Leaves.Approve";
        public const string ManageLeaves = "Permissions.Leaves.Manage";

        // Training Management
        public const string ViewTrainings = "Permissions.Trainings.View";
        public const string RegisterForTraining = "Permissions.Trainings.Register";
        public const string ManageTrainings = "Permissions.Trainings.Manage";

        // Performance Management
        public const string ViewAllEvaluations = "Permissions.Evaluations.ViewAll";
        public const string ViewOwnEvaluations = "Permissions.Evaluations.ViewOwn";
        public const string ManageEvaluations = "Permissions.Evaluations.Manage";

        // Document Management
        public const string ViewAllDocuments = "Permissions.Documents.ViewAll";
        public const string ViewOwnDocuments = "Permissions.Documents.ViewOwn";
        public const string ManageDocuments = "Permissions.Documents.Manage";

        // Position Management
        public const string ViewPositions = "Permissions.Positions.View";
        public const string ManagePositions = "Permissions.Positions.Manage";

        // Contract Management
        public const string ViewAllContracts = "Permissions.Contracts.ViewAll";
        public const string ViewOwnContract = "Permissions.Contracts.ViewOwn";
        public const string ManageContracts = "Permissions.Contracts.Manage";

        // Notification Management
        public const string ViewNotifications = "Permissions.Notifications.View";
        public const string ManageNotifications = "Permissions.Notifications.Manage";

        // Analytics & Reports
        public const string ViewAnalytics = "Permissions.Analytics.View";
        public const string ExportData = "Permissions.Data.Export";
    }

    /// <summary>
    /// Custom authorization policies
    /// </summary>
    public static class Policies
    {
        public const string RequireAdmin = "RequireAdminRole";
        public const string RequireManager = "RequireManagerRole";
        public const string RequireElevated = "RequireElevatedRole";
        public const string RequireAuthenticated = "RequireAuthenticatedUser";
    }
}
