using MesClasses.Models;

namespace EmployeeWebbApi.Repositories
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int id);
        Task<Project> CreateAsync(Project project);
        Task<Project?> UpdateAsync(int id, Project project);
        Task<bool> DeleteAsync(int id);
        Task<bool> AssignEmployeeAsync(int projectId, int employeeId, string role, int allocationPercentage = 100, string? responsibilities = null);
        Task<bool> RemoveEmployeeAsync(int projectId, int employeeId);
        Task<IEnumerable<EmployeeProject>> GetProjectEmployeesAsync(int projectId);
    }

    public interface IPositionRepository
    {
        Task<IEnumerable<Position>> GetAllAsync();
        Task<Position?> GetByIdAsync(int id);
        Task<Position> CreateAsync(Position position);
        Task<Position?> UpdateAsync(int id, Position position);
        Task<bool> DeleteAsync(int id);
    }

    public interface IDocumentRepository
    {
        Task<IEnumerable<Document>> GetAllAsync();
        Task<Document?> GetByIdAsync(int id);
        Task<IEnumerable<Document>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<Document>> GetByTypeAsync(string type);
        Task<Document> CreateAsync(Document document);
        Task<Document?> UpdateAsync(int id, Document document);
        Task<bool> DeleteAsync(int id);
    }

    public interface INotificationRepository
    {
        Task<IEnumerable<Notification>> GetAllAsync();
        Task<IEnumerable<Notification>> GetByEmployeeIdAsync(int? employeeId);
        Task<IEnumerable<Notification>> GetUnreadAsync(int? employeeId);
        Task<Notification?> GetByIdAsync(int id);
        Task<Notification> CreateAsync(Notification notification);
        Task<Notification?> UpdateAsync(int id, Notification notification);
        
        Task<bool> MarkAsReadAsync(int id, int userId);
        
        Task<bool> DeleteAsync(int id);
    }

    public interface IPayrollRepository
    {
        Task<IEnumerable<Payroll>> GetAllAsync();
        Task<Payroll?> GetByIdAsync(int id);
        Task<IEnumerable<Payroll>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<Payroll>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<Payroll> CreateAsync(Payroll payroll);
        Task<Payroll?> UpdateAsync(int id, Payroll payroll);
        Task<bool> DeleteAsync(int id);
    }
}

