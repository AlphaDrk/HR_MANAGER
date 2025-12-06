using MesClasses.Models;

namespace EmployeeWebbApi.Repositories
{
    public interface IContractRepository
    {
        Task<IEnumerable<Contract>> GetAllAsync();
        Task<Contract?> GetByIdAsync(int id);
        Task<IEnumerable<Contract>> GetByEmployeeIdAsync(int employeeId);
        Task<Contract> CreateAsync(Contract contract);
        Task<Contract?> UpdateAsync(int id, Contract contract);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }

    public interface ILeaveRepository
    {
        Task<IEnumerable<Leave>> GetAllAsync();
        Task<Leave?> GetByIdAsync(int id);
        Task<IEnumerable<Leave>> GetByEmployeeIdAsync(int employeeId);
        Task<Leave> CreateAsync(Leave leave);
        Task<Leave?> UpdateAsync(int id, Leave leave);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }

    public interface ITrainingRepository
    {
        Task<IEnumerable<Training>> GetAllAsync();
        Task<Training?> GetByIdAsync(int id);
        Task<Training> CreateAsync(Training training);
        Task<Training?> UpdateAsync(int id, Training training);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> RegisterParticipantAsync(TrainingParticipant participant);
        Task<bool> UpdateParticipantStatusAsync(int participantId, string status);
        Task<bool> EmployeeExistsAsync(int employeeId);
        Task<bool> IsParticipantRegisteredAsync(int trainingId, int employeeId);
        Task<bool> AddParticipantAsync(TrainingParticipant participant);
        Task<bool> RemoveParticipantAsync(int trainingParticipantId);
    }

    public interface IPerformanceEvaluationRepository
    {
        Task<IEnumerable<PerformanceEvaluation>> GetAllAsync();
        Task<PerformanceEvaluation?> GetByIdAsync(int id);
        Task<IEnumerable<PerformanceEvaluation>> GetByEmployeeIdAsync(int employeeId);
        Task<PerformanceEvaluation> CreateAsync(PerformanceEvaluation evaluation);
        Task<PerformanceEvaluation?> UpdateAsync(int id, PerformanceEvaluation evaluation);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}