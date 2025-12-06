using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface ITrainingServices
    {
        Task<List<Training>> GetTrainings();
        Task<Training> GetTraining(int id);
        Task<Training> CreateTraining(Training t);
        Task<bool> UpdateTraining(int id, Training t);
        Task<bool> DeleteTraining(int id);
        Task<(bool success, string? message, string? code)> RegisterParticipant(int trainingId, int employeeId);
        Task<List<TrainingParticipantDTO>> GetTrainingParticipants(int trainingId);
        Task<bool> AddTrainingParticipant(int trainingId, int employeeId);
        Task<bool> RemoveTrainingParticipant(int trainingId, int employeeId);
    }

    public class TrainingParticipantDTO
    {
        public int TrainingParticipantId { get; set; }
        public int TrainingId { get; set; }
        public int EmployeeId { get; set; }
        public string Status { get; set; } = "Registered";
        public string? EmployeeName { get; set; }
        public string? TrainingTitle { get; set; }
    }
}
