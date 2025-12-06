using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

namespace BlazorApp2.Services
{
    public class JwtService
    {
        public static ClaimsPrincipal? ParseToken(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            try
            {
                var handler = new JwtSecurityTokenHandler();
                if (!handler.CanReadToken(token))
                    return null;

                var jwtToken = handler.ReadJwtToken(token);
                var claims = jwtToken.Claims;

                var identity = new ClaimsIdentity(claims, "jwt");
                return new ClaimsPrincipal(identity);
            }
            catch
            {
                return null;
            }
        }

        public static List<string> GetRoles(string? token)
        {
            var principal = ParseToken(token);
            if (principal == null)
                return new List<string>();

            return principal.Claims
                .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
                .Select(c => c.Value)
                .ToList();
        }

        public static string? GetUsername(string? token)
        {
            var principal = ParseToken(token);
            if (principal == null)
                return null;

            return principal.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.Name || c.Type == "name" || c.Type == "unique_name")?
                .Value;
        }

        public static bool HasRole(string? token, string role)
        {
            var roles = GetRoles(token);
            return roles.Contains(role, StringComparer.OrdinalIgnoreCase);
        }

        public static bool HasAnyRole(string? token, params string[] roles)
        {
            var userRoles = GetRoles(token);
            return roles.Any(role => userRoles.Contains(role, StringComparer.OrdinalIgnoreCase));
        }
    }
}

