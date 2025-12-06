using MesClasses.Models;

namespace EmployeeWebbApi.Repositories
{
    public interface IDepartmentRepository
    {
        Task<Department> CreateDepartmentAsync(Department department);
        Task<bool> DeleteDepartmentAsync(int id);
        Task<Department?> GetDepartmentByIdAsync(int id);
        Task<List<Department>> GetAllDepartmentsAsync();
        Task<Department?> UpdateDepartmentAsync(int id, Department department);
    }
}
