using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.DTO
{
    public class RegisterDTO
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
        [EmailAddress]
        public required string Email { get; set; }
    }
}
