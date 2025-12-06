using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class NotificationDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
    }

    public class CreateNotificationDTO
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Message { get; set; } = string.Empty;
        public int? EmployeeId { get; set; }
    }
}

