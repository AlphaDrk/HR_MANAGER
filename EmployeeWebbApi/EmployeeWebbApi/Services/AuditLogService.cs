using EmployeeWebbApi.Data;
using MesClasses.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeWebbApi.Services
{
    public interface IAuditLogService
    {
        Task LogAsync(string userId, string username, string action, string entityType, string? entityId = null, string? details = null, string? ipAddress = null);
        Task<List<AuditLog>> GetLogsAsync(int pageNumber = 1, int pageSize = 50);
        Task<List<AuditLog>> GetUserLogsAsync(string userId, int pageNumber = 1, int pageSize = 50);
        Task<List<AuditLog>> GetEntityLogsAsync(string entityType, string entityId, int pageNumber = 1, int pageSize = 50);
    }

    public class AuditLogService : IAuditLogService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AuditLogService> _logger;

        public AuditLogService(AppDbContext context, ILogger<AuditLogService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task LogAsync(string userId, string username, string action, string entityType, 
            string? entityId = null, string? details = null, string? ipAddress = null)
        {
            try
            {
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Username = username,
                    Action = action,
                    EntityType = entityType,
                    EntityId = entityId,
                    Details = details,
                    IpAddress = ipAddress,
                    Timestamp = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Audit log created: {Action} by {Username} on {EntityType} {EntityId}", 
                    action, username, entityType, entityId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create audit log for action {Action} by {Username}", action, username);
                // Don't throw - audit logging should not break the main flow
            }
        }

        public async Task<List<AuditLog>> GetLogsAsync(int pageNumber = 1, int pageSize = 50)
        {
            return await _context.AuditLogs
                .OrderByDescending(al => al.Timestamp)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<AuditLog>> GetUserLogsAsync(string userId, int pageNumber = 1, int pageSize = 50)
        {
            return await _context.AuditLogs
                .Where(al => al.UserId == userId)
                .OrderByDescending(al => al.Timestamp)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<AuditLog>> GetEntityLogsAsync(string entityType, string entityId, int pageNumber = 1, int pageSize = 50)
        {
            return await _context.AuditLogs
                .Where(al => al.EntityType == entityType && al.EntityId == entityId)
                .OrderByDescending(al => al.Timestamp)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }

    // Audit Action Constants
    public static class AuditActions
    {
        // Authentication & User Management
        public const string UserRegistered = "User.Registered";
        public const string UserActivated = "User.Activated";
        public const string UserApproved = "User.Approved";
        public const string UserRejected = "User.Rejected";
        public const string UserLogin = "User.Login";
        public const string UserLogout = "User.Logout";
        public const string UserPasswordChanged = "User.PasswordChanged";
        public const string UserPasswordReset = "User.PasswordReset";
        public const string UserDeactivated = "User.Deactivated";
        public const string UserReactivated = "User.Reactivated";
        public const string UserDeleted = "User.Deleted";
        public const string UserProfileUpdated = "User.ProfileUpdated";
        
        // Role Management
        public const string RoleCreated = "Role.Created";
        public const string RoleUpdated = "Role.Updated";
        public const string RoleDeleted = "Role.Deleted";
        public const string RoleAssigned = "Role.Assigned";
        public const string RoleRemoved = "Role.Removed";
        
        // Employee Management
        public const string EmployeeCreated = "Employee.Created";
        public const string EmployeeUpdated = "Employee.Updated";
        public const string EmployeeDeleted = "Employee.Deleted";
        
        // Department Management
        public const string DepartmentCreated = "Department.Created";
        public const string DepartmentUpdated = "Department.Updated";
        public const string DepartmentDeleted = "Department.Deleted";
        
        // Sensitive Data Access
        public const string PayrollViewed = "Payroll.Viewed";
        public const string PayrollCreated = "Payroll.Created";
        public const string PayrollUpdated = "Payroll.Updated";
        public const string PayrollDeleted = "Payroll.Deleted";
        
        // Leave Management
        public const string LeaveApproved = "Leave.Approved";
        public const string LeaveRejected = "Leave.Rejected";
        
        // Document Management
        public const string DocumentUploaded = "Document.Uploaded";
        public const string DocumentDownloaded = "Document.Downloaded";
        public const string DocumentDeleted = "Document.Deleted";
    }
}
