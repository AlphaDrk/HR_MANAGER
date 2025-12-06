using Microsoft.EntityFrameworkCore;
using MesClasses.Models;
using EmployeeWebbApi.Data;

namespace EmployeeWebbApi.Repositories
{
    public class ContractRepository : IContractRepository
    {
        private readonly AppDbContext _context;

        public ContractRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Contract>> GetAllAsync()
        {
            return await _context.Contracts
                .Include(c => c.Employee)
                .ToListAsync();
        }

        public async Task<Contract?> GetByIdAsync(int id)
        {
            return await _context.Contracts
                .Include(c => c.Employee)
                .FirstOrDefaultAsync(c => c.ContractId == id);
        }

        public async Task<IEnumerable<Contract>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.Contracts
                .Where(c => c.EmployeeId == employeeId)
                .Include(c => c.Employee)
                .ToListAsync();
        }

        public async Task<Contract> CreateAsync(Contract contract)
        {
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();
            return contract;
        }

        public async Task<Contract?> UpdateAsync(int id, Contract contract)
        {
            var existingContract = await _context.Contracts.FindAsync(id);
            if (existingContract == null)
                return null;

            existingContract.EndDate = contract.EndDate;
            existingContract.Salary = contract.Salary;
            existingContract.ContractType = contract.ContractType;
            existingContract.ContractDetails = contract.ContractDetails;
            existingContract.IsActive = contract.IsActive;

            await _context.SaveChangesAsync();
            return existingContract;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null)
                return false;

            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Contracts.AnyAsync(c => c.ContractId == id);
        }
    }

    public class LeaveRepository : ILeaveRepository
    {
        private readonly AppDbContext _context;

        public LeaveRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Leave>> GetAllAsync()
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .ToListAsync();
        }

        public async Task<Leave?> GetByIdAsync(int id)
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .FirstOrDefaultAsync(l => l.LeaveId == id);
        }

        public async Task<IEnumerable<Leave>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.Leaves
                .Where(l => l.EmployeeId == employeeId)
                .Include(l => l.Employee)
                .ToListAsync();
        }

        public async Task<Leave> CreateAsync(Leave leave)
        {
            _context.Leaves.Add(leave);
            await _context.SaveChangesAsync();
            return leave;
        }

        public async Task<Leave?> UpdateAsync(int id, Leave leave)
        {
            var existingLeave = await _context.Leaves.FindAsync(id);
            if (existingLeave == null)
                return null;

            existingLeave.Status = leave.Status;
            existingLeave.Comments = leave.Comments;
            existingLeave.ApprovalDate = leave.ApprovalDate;
            existingLeave.ApprovedBy = leave.ApprovedBy;

            await _context.SaveChangesAsync();
            return existingLeave;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var leave = await _context.Leaves.FindAsync(id);
            if (leave == null)
                return false;

            _context.Leaves.Remove(leave);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Leaves.AnyAsync(l => l.LeaveId == id);
        }
    }
}