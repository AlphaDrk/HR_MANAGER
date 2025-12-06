using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp2.Models
{
    public class Training
    {
        public int TrainingId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Trainer { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string? Location { get; set; }
        
        [StringLength(50)]
        public string DeliveryMethod { get; set; } = "In-Person";
        
        public decimal? Cost { get; set; }
        
        public int MaxParticipants { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; } = "Scheduled";
        
        [StringLength(100)]
        public string? Category { get; set; }

        public string? ManagerUserId { get; set; }
        
        [StringLength(500)]
        public string? Prerequisites { get; set; }
        
        [StringLength(500)]
        public string? LearningObjectives { get; set; }
        
        [StringLength(500)]
        public string? Materials { get; set; }
        
        public bool CertificationOffered { get; set; } = false;
        
        [StringLength(200)]
        public string? CertificationName { get; set; }
        
        public int DurationHours { get; set; } = 0;
        
        [StringLength(500)]
        public string? TrainerBio { get; set; }
        
        [StringLength(255)]
        public string? ThumbnailUrl { get; set; }
        
        public int CurrentParticipants { get; set; } = 0;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public int EnrolledCount => CurrentParticipants;
        
        public int AvailableSeats => MaxParticipants - CurrentParticipants;
    }
}
