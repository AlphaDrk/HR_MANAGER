using Microsoft.EntityFrameworkCore;
using MesClasses.Models;
using EmployeeWebbApi.Data;

namespace EmployeeWebbApi.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _context;

        public ProjectRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.EmployeeProjects)
                    .ThenInclude(ep => ep.Employee)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.EmployeeProjects)
                    .ThenInclude(ep => ep.Employee)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Project> CreateAsync(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task<Project?> UpdateAsync(int id, Project project)
        {
            var existing = await _context.Projects.FindAsync(id);
            if (existing == null) return null;

            existing.Name = project.Name;
            existing.Description = project.Description;
            existing.StartDate = project.StartDate;
            existing.EndDate = project.EndDate;
            existing.ActualEndDate = project.ActualEndDate;
            existing.Status = project.Status;
            existing.Budget = project.Budget;
            existing.ActualCost = project.ActualCost;
            existing.ProjectManager = project.ProjectManager;
            existing.Client = project.Client;
            existing.CompletionPercentage = project.CompletionPercentage;
            existing.Priority = project.Priority;
            existing.Category = project.Category;
            existing.Tags = project.Tags;
            existing.Deliverables = project.Deliverables;
            existing.RisksAndIssues = project.RisksAndIssues;
            existing.PhotoUrl = project.PhotoUrl;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return false;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignEmployeeAsync(int projectId, int employeeId, string role, int allocationPercentage = 100, string? responsibilities = null)
        {
            var exists = await _context.EmployeeProjects
                .AnyAsync(ep => ep.ProjectId == projectId && ep.EmployeeId == employeeId);
            if (exists) return false;

            var employeeProject = new EmployeeProject
            {
                ProjectId = projectId,
                EmployeeId = employeeId,
                Role = role,
                AllocationPercentage = allocationPercentage,
                Responsibilities = responsibilities
            };

            _context.EmployeeProjects.Add(employeeProject);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveEmployeeAsync(int projectId, int employeeId)
        {
            var employeeProject = await _context.EmployeeProjects
                .FirstOrDefaultAsync(ep => ep.ProjectId == projectId && ep.EmployeeId == employeeId);
            if (employeeProject == null) return false;

            _context.EmployeeProjects.Remove(employeeProject);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<EmployeeProject>> GetProjectEmployeesAsync(int projectId)
        {
            return await _context.EmployeeProjects
                .Include(ep => ep.Employee)
                .Where(ep => ep.ProjectId == projectId)
                .ToListAsync();
        }
    }

    public class PositionRepository : IPositionRepository
    {
        private readonly AppDbContext _context;

        public PositionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Position>> GetAllAsync()
        {
            return await _context.Positions
                .Include(p => p.Employees)
                .ToListAsync();
        }

        public async Task<Position?> GetByIdAsync(int id)
        {
            return await _context.Positions
                .Include(p => p.Employees)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Position> CreateAsync(Position position)
        {
            _context.Positions.Add(position);
            await _context.SaveChangesAsync();
            return position;
        }

        public async Task<Position?> UpdateAsync(int id, Position position)
        {
            var existing = await _context.Positions.FindAsync(id);
            if (existing == null) return null;

            existing.Title = position.Title;
            existing.Description = position.Description;
            existing.BaseSalary = position.BaseSalary;
            existing.MaxSalary = position.MaxSalary;
            existing.Level = position.Level;
            existing.Department = position.Department;
            existing.Status = position.Status;
            existing.OpenPositions = position.OpenPositions;
            existing.RequiredSkills = position.RequiredSkills;
            existing.Responsibilities = position.Responsibilities;
            existing.YearsOfExperience = position.YearsOfExperience;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var position = await _context.Positions.FindAsync(id);
            if (position == null) return false;

            _context.Positions.Remove(position);
            await _context.SaveChangesAsync();
            return true;
        }
    }

    public class DocumentRepository : IDocumentRepository
    {
        private readonly AppDbContext _context;

        public DocumentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Document>> GetAllAsync()
        {
            return await _context.Documents
                .Include(d => d.Employee)
                .ToListAsync();
        }

        public async Task<Document?> GetByIdAsync(int id)
        {
            return await _context.Documents
                .Include(d => d.Employee)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Document>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.Documents
                .Where(d => d.EmployeeId == employeeId)
                .Include(d => d.Employee)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetByTypeAsync(string type)
        {
            return await _context.Documents
                .Where(d => d.Type == type)
                .Include(d => d.Employee)
                .ToListAsync();
        }

        public async Task<Document> CreateAsync(Document document)
        {
            _context.Documents.Add(document);
            await _context.SaveChangesAsync();
            return document;
        }

        public async Task<Document?> UpdateAsync(int id, Document document)
        {
            var existing = await _context.Documents.FindAsync(id);
            if (existing == null) return null;

            existing.FileName = document.FileName;
            existing.FilePath = document.FilePath;
            existing.Type = document.Type;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var document = await _context.Documents.FindAsync(id);
            if (document == null) return false;

            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
            return true;
        }
    }

    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _context;

        public NotificationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Notification>> GetAllAsync()
        {
            return await _context.Notifications
                .Include(n => n.Employee)
                .OrderByDescending(n => n.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetByEmployeeIdAsync(int? employeeId)
        {
            if (employeeId == null)
                return await _context.Notifications
                    .Where(n => n.EmployeeId == null)
                    .OrderByDescending(n => n.Date)
                    .ToListAsync();

            return await _context.Notifications
                .Where(n => n.EmployeeId == employeeId)
                .Include(n => n.Employee)
                .OrderByDescending(n => n.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetUnreadAsync(int? employeeId)
        {
            var query = _context.Notifications.Where(n => !n.IsRead);
            
            if (employeeId != null)
                query = query.Where(n => n.EmployeeId == employeeId || n.EmployeeId == null);
            else
                query = query.Where(n => n.EmployeeId == null);

            return await query
                .Include(n => n.Employee)
                .OrderByDescending(n => n.Date)
                .ToListAsync();
        }

        public async Task<Notification?> GetByIdAsync(int id)
        {
            return await _context.Notifications
                .Include(n => n.Employee)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<Notification> CreateAsync(Notification notification)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return notification;
        }

        public async Task<Notification?> UpdateAsync(int id, Notification notification)
        {
            var existing = await _context.Notifications.FindAsync(id);
            if (existing == null) return null;

            existing.Title = notification.Title;
            existing.Message = notification.Message;
            existing.IsRead = notification.IsRead;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> MarkAsReadAsync(int id, int userId)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return false;

            // IMPORTANT: Current implementation marks notification as globally read
            // This is the ROOT CAUSE of the bug where one user's read status affects all users
            // 
            // PROPER FIX: Create NotificationReadStatus table with (NotificationId, UserId, IsRead) composite key
            // Then check: var readStatus = await _context.NotificationReadStatuses
            //     .FirstOrDefaultAsync(x => x.NotificationId == id && x.UserId == userId);
            // This ensures each user has their own read/unread status per notification
            
            // TEMPORARY FIX: Mark globally but accept userId for future per-user tracking
            notification.IsRead = true;
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return false;

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
            return true;
        }
    }

    public class PayrollRepository : IPayrollRepository
    {
        private readonly AppDbContext _context;

        public PayrollRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payroll>> GetAllAsync()
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .OrderByDescending(p => p.PayDate)
                .ToListAsync();
        }

        public async Task<Payroll?> GetByIdAsync(int id)
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Payroll>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.Payrolls
                .Where(p => p.EmployeeId == employeeId)
                .Include(p => p.Employee)
                .OrderByDescending(p => p.PayDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payroll>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Payrolls
                .Where(p => p.PayDate >= startDate && p.PayDate <= endDate)
                .Include(p => p.Employee)
                .OrderByDescending(p => p.PayDate)
                .ToListAsync();
        }

        public async Task<Payroll> CreateAsync(Payroll payroll)
        {
            _context.Payrolls.Add(payroll);
            await _context.SaveChangesAsync();
            return payroll;
        }

        public async Task<Payroll?> UpdateAsync(int id, Payroll payroll)
        {
            var existing = await _context.Payrolls.FindAsync(id);
            if (existing == null) return null;

            existing.PayDate = payroll.PayDate;
            existing.PayPeriod = payroll.PayPeriod;
            existing.BasicSalary = payroll.BasicSalary;
            existing.Bonus = payroll.Bonus;
            existing.Overtime = payroll.Overtime;
            existing.Allowances = payroll.Allowances;
            existing.Deductions = payroll.Deductions;
            existing.TaxDeduction = payroll.TaxDeduction;
            existing.SocialSecurityDeduction = payroll.SocialSecurityDeduction;
            existing.Status = payroll.Status;
            existing.PaymentMethod = payroll.PaymentMethod;
            existing.Notes = payroll.Notes;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var payroll = await _context.Payrolls.FindAsync(id);
            if (payroll == null) return false;

            _context.Payrolls.Remove(payroll);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

