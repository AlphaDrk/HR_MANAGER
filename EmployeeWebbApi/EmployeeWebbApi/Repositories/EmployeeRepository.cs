using EmployeeWebbApi.Data;
using MesClasses.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeWebbApi.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp == null || emp.IsDeleted) return false;
            
            // Soft delete instead of hard delete
            emp.IsDeleted = true;
            emp.DeletedAt = DateTime.UtcNow;
            emp.Status = "Terminated";
            
            _context.Entry(emp).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Employee?> GetEmployee(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.EmployeeId == id && !e.IsDeleted);
        }

        public async Task<Employee?> GetEmployeeByEmail(string email)
        {
            return await _context.Employees.FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<Employee?> GetEmployeeByUsername(string username)
        {
            // Try to find employee by matching with ApplicationUser username
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null) return null;

            // Find employee by email match (assuming email is the link)
            return await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Email == user.Email && !e.IsDeleted);
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            return await _context.Employees
                .Include(e => e.Department)
                .Where(e => !e.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<Employee>> Search(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return await GetEmployees();
            return await _context.Employees
                .Include(e => e.Department)
                .Where(e => !e.IsDeleted && (e.FirstName.Contains(name) || e.LastName.Contains(name)))
                .ToListAsync();
        }

        public async Task<Employee?> UpdateEmployee(Employee employee)
        {
            var exists = await _context.Employees.AnyAsync(e => e.EmployeeId == employee.EmployeeId);
            if (!exists) return null;

            _context.Entry(employee).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return employee;
        }
    }
}
