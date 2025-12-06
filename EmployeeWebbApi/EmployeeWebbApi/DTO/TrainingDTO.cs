using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class TrainingDTO
    {
        public int TrainingId { get; set; }
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        [Required]
        public string Trainer { get; set; } = string.Empty;
        
        public string? Location { get; set; }
        
        public decimal? Cost { get; set; }
        
        public int MaxParticipants { get; set; }
        
        public int CurrentParticipants { get; set; }
        
        public string? ManagerUserId { get; set; }
        
        public string? ManagerUserName { get; set; }
    }

    public class CreateTrainingDTO
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        [Required]
        public string Trainer { get; set; } = string.Empty;
        
        public string? Location { get; set; }
        
        public decimal? Cost { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int MaxParticipants { get; set; }
        
        public string? ManagerUserId { get; set; }
        
        public string? DeliveryMethod { get; set; }
        
        public string? Category { get; set; }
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