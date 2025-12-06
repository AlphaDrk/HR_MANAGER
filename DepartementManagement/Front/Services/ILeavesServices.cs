using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface ILeavesServices
    {
        Task<List<Leave>> GetLeaves();
        Task<Leave> GetLeave(int id);
        Task<Leave> CreateLeave(Leave l);
        Task<bool> UpdateLeave(int id, Leave l);
        Task<bool> DeleteLeave(int id);
        Task<bool> ApproveLeave(int id, string status, string? comments = null);
    }
}
