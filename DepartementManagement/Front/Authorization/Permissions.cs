namespace BlazorApp2.Authorization
{
    /// <summary>
    /// Permission constants matching backend exactly
    /// </summary>
    public static class Permissions
    {
        // 👥 User Management
        public const string ViewUsers = "Permissions.Users.View";                           // 👁️ View all users
        public const string CreateUsers = "Permissions.Users.Create";                       // ➕ Create new users
        public const string EditUsers = "Permissions.Users.Edit";                           // ✏️ Edit user details
        public const string DeleteUsers = "Permissions.Users.Delete";                       // 🗑️ Delete users
        public const string ManageRoles = "Permissions.Users.ManageRoles";                  // 🔄 Change user roles

        // 👨‍💼 Employee Management
        public const string ViewAllEmployees = "Permissions.Employees.ViewAll";         // 👁️ View all employees
        public const string ViewOwnEmployee = "Permissions.Employees.ViewOwn";           // 👤 View own profile
        public const string CreateEmployees = "Permissions.Employees.Create";            // ➕ Create employees
        public const string EditEmployees = "Permissions.Employees.Edit";               // ✏️ Edit employees
        public const string DeleteEmployees = "Permissions.Employees.Delete";           // 🗑️ Delete employees

        // 🏢 Department Management
        public const string ViewDepartments = "Permissions.Departments.View";           // 👁️ View departments
        public const string ManageDepartments = "Permissions.Departments.Manage";       // ⚙️ Manage departments

        // 📊 Project Management
        public const string ViewProjects = "Permissions.Projects.View";                 // 👁️ View projects
        public const string ManageProjects = "Permissions.Projects.Manage";             // ⚙️ Manage projects

        // 💰 Payroll Management
        public const string ViewAllPayrolls = "Permissions.Payrolls.ViewAll";           // 👁️ View all payrolls
        public const string ViewOwnPayroll = "Permissions.Payrolls.ViewOwn";             // 👤 View own payroll
        public const string ManagePayrolls = "Permissions.Payrolls.Manage";              // ⚙️ Manage payrolls

        // 🏖️ Leave Management
        public const string ViewAllLeaves = "Permissions.Leaves.ViewAll";               // 👁️ View all leaves
        public const string ViewOwnLeaves = "Permissions.Leaves.ViewOwn";                 // 👤 View own leaves
        public const string CreateOwnLeave = "Permissions.Leaves.CreateOwn";             // ➕ Create own leave
        public const string EditOwnLeave = "Permissions.Leaves.EditOwn";                 // ✏️ Edit own leave
        public const string ApproveLeaves = "Permissions.Leaves.Approve";                 // ✅ Approve leaves
        public const string ManageLeaves = "Permissions.Leaves.Manage";                  // ⚙️ Manage leaves

        // 📚 Training Management
        public const string ViewTrainings = "Permissions.Trainings.View";               // 👁️ View trainings
        public const string ManageTrainings = "Permissions.Trainings.Manage";           // ⚙️ Manage trainings

        // 📈 Performance Management
        public const string ViewAllEvaluations = "Permissions.Evaluations.ViewAll";     // 👁️ View all evaluations
        public const string ViewOwnEvaluations = "Permissions.Evaluations.ViewOwn";      // 👤 View own evaluations
        public const string ManageEvaluations = "Permissions.Evaluations.Manage";        // ⚙️ Manage evaluations

        // 📄 Document Management
        public const string ViewAllDocuments = "Permissions.Documents.ViewAll";         // 👁️ View all documents
        public const string ViewOwnDocuments = "Permissions.Documents.ViewOwn";          // 👤 View own documents
        public const string ManageDocuments = "Permissions.Documents.Manage";            // ⚙️ Manage documents

        // 💼 Position Management
        public const string ViewPositions = "Permissions.Positions.View";               // 👁️ View positions
        public const string ManagePositions = "Permissions.Positions.Manage";           // ⚙️ Manage positions

        // 📝 Contract Management
        public const string ViewAllContracts = "Permissions.Contracts.ViewAll";         // 👁️ View all contracts
        public const string ViewOwnContract = "Permissions.Contracts.ViewOwn";            // 👤 View own contract
        public const string ManageContracts = "Permissions.Contracts.Manage";            // ⚙️ Manage contracts

        // 🔔 Notification Management
        public const string ViewNotifications = "Permissions.Notifications.View";       // 👁️ View notifications
        public const string ManageNotifications = "Permissions.Notifications.Manage";   // ⚙️ Manage notifications

        // 📊 Analytics & Reports
        public const string ViewAnalytics = "Permissions.Analytics.View";                // 📊 View analytics
        public const string ExportData = "Permissions.Data.Export";                      // 💾 Export data
    }

    /// <summary>
    /// Role constants matching backend
    /// </summary>
    public static class Roles
    {
        public const string Admin = "Admin";           // 👑 Full system access
        public const string Manager = "Manager";       // 👨‍💼 Department management
        public const string Employee = "Employee";     // 🧑 Employee access
    }
}
