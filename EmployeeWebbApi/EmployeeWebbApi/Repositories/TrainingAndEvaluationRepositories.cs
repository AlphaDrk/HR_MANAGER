using Microsoft.EntityFrameworkCore;
using MesClasses.Models;
using EmployeeWebbApi.Data;

namespace EmployeeWebbApi.Repositories
{
    public class TrainingRepository : ITrainingRepository
    {
        private readonly AppDbContext _context;

        public TrainingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Training>> GetAllAsync()
        {
            return await _context.Trainings
                .Include(t => t.Participants!)
                    .ThenInclude(p => p.Employee)
                .ToListAsync();
        }

        public async Task<Training?> GetByIdAsync(int id)
        {
            return await _context.Trainings
                .Include(t => t.Participants!)
                    .ThenInclude(p => p.Employee)
                .FirstOrDefaultAsync(t => t.TrainingId == id);
        }

        public async Task<Training> CreateAsync(Training training)
        {
            _context.Trainings.Add(training);
            await _context.SaveChangesAsync();
            return training;
        }

        public async Task<Training?> UpdateAsync(int id, Training training)
        {
            var existingTraining = await _context.Trainings.FindAsync(id);
            if (existingTraining == null)
                return null;

            existingTraining.Title = training.Title;
            existingTraining.Description = training.Description;
            existingTraining.StartDate = training.StartDate;
            existingTraining.EndDate = training.EndDate;
            existingTraining.Trainer = training.Trainer;
            existingTraining.Location = training.Location;
            existingTraining.Cost = training.Cost;
            existingTraining.MaxParticipants = training.MaxParticipants;

            await _context.SaveChangesAsync();
            return existingTraining;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var training = await _context.Trainings.FindAsync(id);
            if (training == null)
                return false;

            _context.Trainings.Remove(training);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Trainings.AnyAsync(t => t.TrainingId == id);
        }

        public async Task<bool> RegisterParticipantAsync(TrainingParticipant participant)
        {
            // Check if employee exists
            var employeeExists = await _context.Employees.AnyAsync(e => e.EmployeeId == participant.EmployeeId && !e.IsDeleted);
            if (!employeeExists)
                return false;

            // Check if training exists and get participant count
            var training = await _context.Trainings
                .Include(t => t.Participants)
                .FirstOrDefaultAsync(t => t.TrainingId == participant.TrainingId);

            if (training == null)
                return false;

            // Check if already registered
            var alreadyRegistered = await _context.TrainingParticipants
                .AnyAsync(tp => tp.TrainingId == participant.TrainingId && tp.EmployeeId == participant.EmployeeId);
            
            if (alreadyRegistered)
                return false;

            // Check if training is full
            if (training.Participants?.Count >= training.MaxParticipants)
                return false;

            _context.TrainingParticipants.Add(participant);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateParticipantStatusAsync(int participantId, string status)
        {
            var participant = await _context.TrainingParticipants.FindAsync(participantId);
            if (participant == null)
                return false;

            participant.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EmployeeExistsAsync(int employeeId)
        {
            return await _context.Employees.AnyAsync(e => e.EmployeeId == employeeId && !e.IsDeleted);
        }

        public async Task<bool> IsParticipantRegisteredAsync(int trainingId, int employeeId)
        {
            return await _context.TrainingParticipants
                .AnyAsync(tp => tp.TrainingId == trainingId && tp.EmployeeId == employeeId);
        }

        public async Task<bool> AddParticipantAsync(TrainingParticipant participant)
        {
            try
            {
                _context.TrainingParticipants.Add(participant);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveParticipantAsync(int trainingParticipantId)
        {
            try
            {
                var participant = await _context.TrainingParticipants.FindAsync(trainingParticipantId);
                if (participant == null)
                    return false;

                _context.TrainingParticipants.Remove(participant);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    public class PerformanceEvaluationRepository : IPerformanceEvaluationRepository
    {
        private readonly AppDbContext _context;

        public PerformanceEvaluationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PerformanceEvaluation>> GetAllAsync()
        {
            return await _context.PerformanceEvaluations
                .Include(pe => pe.Employee)
                .ToListAsync();
        }

        public async Task<PerformanceEvaluation?> GetByIdAsync(int id)
        {
            return await _context.PerformanceEvaluations
                .Include(pe => pe.Employee)
                .FirstOrDefaultAsync(pe => pe.EvaluationId == id);
        }

        public async Task<IEnumerable<PerformanceEvaluation>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.PerformanceEvaluations
                .Where(pe => pe.EmployeeId == employeeId)
                .Include(pe => pe.Employee)
                .ToListAsync();
        }

        public async Task<PerformanceEvaluation> CreateAsync(PerformanceEvaluation evaluation)
        {
            _context.PerformanceEvaluations.Add(evaluation);
            await _context.SaveChangesAsync();
            return evaluation;
        }

        public async Task<PerformanceEvaluation?> UpdateAsync(int id, PerformanceEvaluation evaluation)
        {
            var existingEvaluation = await _context.PerformanceEvaluations.FindAsync(id);
            if (existingEvaluation == null)
                return null;

            existingEvaluation.PerformanceRating = evaluation.PerformanceRating;
            existingEvaluation.Objectives = evaluation.Objectives;
            existingEvaluation.Achievements = evaluation.Achievements;
            existingEvaluation.AreasForImprovement = evaluation.AreasForImprovement;
            existingEvaluation.TrainingRecommendations = evaluation.TrainingRecommendations;
            existingEvaluation.EvaluatorComments = evaluation.EvaluatorComments;
            existingEvaluation.EmployeeComments = evaluation.EmployeeComments;
            existingEvaluation.Status = evaluation.Status;
            existingEvaluation.AcknowledgedDate = evaluation.AcknowledgedDate;

            await _context.SaveChangesAsync();
            return existingEvaluation;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var evaluation = await _context.PerformanceEvaluations.FindAsync(id);
            if (evaluation == null)
                return false;

            _context.PerformanceEvaluations.Remove(evaluation);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.PerformanceEvaluations.AnyAsync(pe => pe.EvaluationId == id);
        }
    }
}