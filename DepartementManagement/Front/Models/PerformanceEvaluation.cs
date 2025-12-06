using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Models
{
    public class PerformanceEvaluation
    {
        public int EvaluationId { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        
        [Required]
        public DateTime EvaluationDate { get; set; } = DateTime.Now;
        
        [Required]
        [StringLength(50)]
        public string EvaluationPeriod { get; set; } = string.Empty;
        
        [Range(1, 5)]
        public int PerformanceRating { get; set; }
        
        [Range(1, 5)]
        public int? QualityOfWork { get; set; }
        
        [Range(1, 5)]
        public int? Productivity { get; set; }
        
        [Range(1, 5)]
        public int? Communication { get; set; }
        
        [Range(1, 5)]
        public int? Teamwork { get; set; }
        
        [Range(1, 5)]
        public int? Leadership { get; set; }
        
        [Range(1, 5)]
        public int? Initiative { get; set; }
        
        [Required]
        [StringLength(2000)]
        public string Objectives { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string? Achievements { get; set; }
        
        [StringLength(2000)]
        public string? AreasForImprovement { get; set; }
        
        [StringLength(1000)]
        public string? TrainingRecommendations { get; set; }
        
        [Required]
        [StringLength(2000)]
        public string EvaluatorComments { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string? EmployeeComments { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Draft";
        
        [StringLength(100)]
        public string? EvaluatorId { get; set; }
        
        [StringLength(100)]
        public string? EvaluatorName { get; set; }
        
        public DateTime? AcknowledgedDate { get; set; }
        
        public DateTime? ReviewedDate { get; set; }
        
        [StringLength(100)]
        public string? ReviewedBy { get; set; }
        
        public decimal? SuggestedSalaryIncrease { get; set; }
        
        [StringLength(100)]
        public string? PromotionRecommendation { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public double AverageRating
        {
            get
            {
                var ratings = new[] { QualityOfWork, Productivity, Communication, Teamwork, Leadership, Initiative };
                var validRatings = ratings.Where(r => r.HasValue).Select(r => r!.Value).ToList();
                return validRatings.Any() ? validRatings.Average() : PerformanceRating;
            }
        }
    }
}
