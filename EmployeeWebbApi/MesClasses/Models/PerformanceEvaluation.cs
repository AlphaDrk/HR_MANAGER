using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesClasses.Models
{
    public class PerformanceEvaluation
    {
        [Key]
        public int EvaluationId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee? Employee { get; set; }

        [Required]
        public DateTime EvaluationDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string EvaluationPeriod { get; set; } = string.Empty; // e.g., "2025-Q1", "2025-H1", "Annual-2025"

        [Range(1, 5)]
        public int PerformanceRating { get; set; } // 1-5 scale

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
        [MaxLength(2000)]
        public string Objectives { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Achievements { get; set; }

        [MaxLength(2000)]
        public string? AreasForImprovement { get; set; }

        [MaxLength(1000)]
        public string? TrainingRecommendations { get; set; }

        [Required]
        [MaxLength(2000)]
        public string EvaluatorComments { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? EmployeeComments { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Draft"; // Draft, Completed, Acknowledged, Reviewed

        [MaxLength(100)]
        public string? EvaluatorId { get; set; }

        [MaxLength(100)]
        public string? EvaluatorName { get; set; }

        public DateTime? AcknowledgedDate { get; set; }

        public DateTime? ReviewedDate { get; set; }

        [MaxLength(100)]
        public string? ReviewedBy { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? SuggestedSalaryIncrease { get; set; }

        [MaxLength(100)]
        public string? PromotionRecommendation { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public double AverageRating
        {
            get
            {
                var ratings = new List<int?> { QualityOfWork, Productivity, Communication, Teamwork, Leadership, Initiative };
                var validRatings = ratings.Where(r => r.HasValue).Select(r => r!.Value).ToList();
                return validRatings.Any() ? validRatings.Average() : PerformanceRating;
            }
        }
    }
}