using MesClasses.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeWebbApi.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetEmployees();
        Task<Employee?> GetEmployee(int id);
        Task<Employee?> GetEmployeeByEmail(string email);
        Task<Employee?> GetEmployeeByUsername(string username);
        Task<Employee> AddEmployee(Employee employee);
        Task<Employee?> UpdateEmployee(Employee employee);
        Task<bool> DeleteEmployee(int id);
        Task<IEnumerable<Employee>> Search(string name);
    }
}
