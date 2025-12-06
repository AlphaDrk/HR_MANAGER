using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class PerformanceEvaluationDTO
    {
        public int EvaluationId { get; set; }
        
        public int EmployeeId { get; set; }
        
        public DateTime EvaluationDate { get; set; }
        
        [Required]
        public string EvaluationPeriod { get; set; } = string.Empty;
        
        [Range(1, 5)]
        public int PerformanceRating { get; set; }
        
        public string Objectives { get; set; } = string.Empty;
        
        public string? Achievements { get; set; }
        
        public string? AreasForImprovement { get; set; }
        
        public string? TrainingRecommendations { get; set; }
        
        public string EvaluatorComments { get; set; } = string.Empty;
        
        public string? EmployeeComments { get; set; }
        
        public string Status { get; set; } = "Draft";
        
        public string? EvaluatorId { get; set; }
        
        public DateTime? AcknowledgedDate { get; set; }
        
        // Additional properties for display
        public string? EmployeeName { get; set; }
        public string? EvaluatorName { get; set; }
    }

    public class CreateEvaluationDTO
    {
        [Required]
        public int EmployeeId { get; set; }
        
        [Required]
        public string EvaluationPeriod { get; set; } = string.Empty;
        
        [Range(1, 5)]
        public int PerformanceRating { get; set; }
        
        [Required]
        public string Objectives { get; set; } = string.Empty;
        
        public string? Achievements { get; set; }
        
        public string? AreasForImprovement { get; set; }
        
        public string? TrainingRecommendations { get; set; }
        
        [Required]
        public string EvaluatorComments { get; set; } = string.Empty;
    }

    public class UpdateEvaluationDTO
    {
        [Range(1, 5)]
        public int? PerformanceRating { get; set; }
        
        public string? Objectives { get; set; }
        
        public string? Achievements { get; set; }
        
        public string? AreasForImprovement { get; set; }
        
        public string? TrainingRecommendations { get; set; }
        
        public string? EvaluatorComments { get; set; }
        
        public string? Status { get; set; }
    }

    public class EmployeeEvaluationResponseDTO
    {
        public int EvaluationId { get; set; }
        
        [Required]
        public string EmployeeComments { get; set; } = string.Empty;
    }
}