using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface IProjectServices
    {
        Task<List<Project>> GetProjects();
        Task<Project> GetProject(int id);
        Task<Project> CreateProject(Project project);
        Task<bool> UpdateProject(int id, Project project);
        Task<bool> DeleteProject(int id);
        Task<bool> AssignEmployee(int projectId, int employeeId, string role, int allocationPercentage = 100, string? responsibilities = null);
        Task<bool> RemoveEmployee(int projectId, int employeeId);
    }
}

