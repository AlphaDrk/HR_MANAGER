using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesClasses.Models
{
    public class Training
    {
        [Key]
        public int TrainingId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [MaxLength(200)]
        public string Trainer { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(50)]
        public string DeliveryMethod { get; set; } = "In-Person"; // In-Person, Online, Hybrid

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Cost { get; set; }

        public int MaxParticipants { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Scheduled"; // Scheduled, In Progress, Completed, Cancelled

        [MaxLength(100)]
        public string? Category { get; set; } // Technical, Soft Skills, Leadership, Compliance

        [MaxLength(500)]
        public string? Prerequisites { get; set; }

        [MaxLength(500)]
        public string? LearningObjectives { get; set; }

        [MaxLength(500)]
        public string? Materials { get; set; }

        public bool CertificationOffered { get; set; } = false;

        [MaxLength(200)]
        public string? CertificationName { get; set; }

        public int DurationHours { get; set; } = 0;

        [MaxLength(500)]
        public string? TrainerBio { get; set; }

        [MaxLength(255)]
        public string? ThumbnailUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public string? ManagerUserId { get; set; }

        public virtual ICollection<TrainingParticipant>? Participants { get; set; }

        [NotMapped]
        public int EnrolledCount => Participants?.Count ?? 0;

        [NotMapped]
        public int AvailableSeats => MaxParticipants - EnrolledCount;
    }

    public class TrainingParticipant
    {
        [Key]
        public int TrainingParticipantId { get; set; }

        public int TrainingId { get; set; }
        [ForeignKey("TrainingId")]
        public virtual Training? Training { get; set; }

        public int EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public virtual Employee? Employee { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string Status { get; set; } = "Registered"; // Registered, Attended, Completed, Cancelled, No-Show

        [MaxLength(500)]
        public string? CompletionCertificate { get; set; }

        public DateTime? CompletionDate { get; set; }

        [Range(1, 5)]
        public int? FeedbackRating { get; set; }

        [MaxLength(1000)]
        public string? FeedbackComments { get; set; }

        public int AttendancePercentage { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Score { get; set; }

        public bool Passed { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}