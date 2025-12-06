using System.Threading.Tasks;

namespace BlazorApp2.Services
{
    public interface IAuthService
    {
        Task<bool> Login(string username, string password);
        Task<(bool success, string? message, string? code)> LoginWithDetails(string username, string password);
        Task<(bool success, string? message)> Register(string username, string email, string password);
        Task<(bool success, string? message)> ActivateAccount(string token);
        Task<(bool success, string? message)> ResendActivationEmail(string email);
        Task<string?> GetToken();
        Task SetToken(string token);
        Task Logout();
        Task<bool> VerifyToken();
    }
}
