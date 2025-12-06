namespace EmployeeWebbApi.DTO
{
    public class LoginDTO
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }

    public class ForgotPasswordDTO
    {
        public required string Email { get; set; }
        public required string ResetUrl { get; set; } // Frontend URL for reset page
    }

    public class ResetPasswordDTO
    {
        public required string Email { get; set; }
        public required string Token { get; set; }
        public required string NewPassword { get; set; }
    }
}
