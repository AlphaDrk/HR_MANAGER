using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface IPayrollServices
    {
        Task<List<Payroll>> GetPayrolls(int? employeeId = null, DateTime? startDate = null, DateTime? endDate = null);
        Task<Payroll> GetPayroll(int id);
        Task<Payroll> CreatePayroll(Payroll payroll);
        Task<bool> UpdatePayroll(int id, Payroll payroll);
        Task<bool> DeletePayroll(int id);
    }
}

