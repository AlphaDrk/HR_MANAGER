using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface IEmployeeServices
    {
        Task<List<Employee>> GetEmployees();
        Task<Employee> GetEmployee(int id);
        Task<Employee> CreateEmployee(Employee employee);
        Task<bool> UpdateEmployee(int id, Employee employee);
        Task<bool> DeleteEmployee(int id);
        Task<List<Employee>> Search(string name);
        Task<BulkDeleteResult> BulkDelete(List<int> ids);
        Task<List<Employee>> BulkExport(List<int> ids);
        Task<bool> AssignToPosition(int employeeId, int positionId);
        Task<bool> RemoveFromPosition(int employeeId, int positionId);
    }

    public class BulkDeleteResult
    {
        public string Message { get; set; } = string.Empty;
        public int DeletedCount { get; set; }
        public int TotalRequested { get; set; }
        public List<string>? Errors { get; set; }
    }
}
