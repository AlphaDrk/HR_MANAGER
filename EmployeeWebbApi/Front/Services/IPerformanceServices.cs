using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface IPerformanceServices
    {
        Task<List<PerformanceEvaluation>> GetEvaluations();
        Task<PerformanceEvaluation> GetEvaluation(int id);
        Task<PerformanceEvaluation> CreateEvaluation(PerformanceEvaluation ev);
        Task<bool> UpdateEvaluation(int id, PerformanceEvaluation ev);
        Task<bool> DeleteEvaluation(int id);
    }
}
