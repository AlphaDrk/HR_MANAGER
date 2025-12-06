using Microsoft.JSInterop;
using System.Net.Http.Json;
using BlazorApp2.Services;

namespace BlazorApp2.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _http;
        private readonly HttpClient _authHttp;
        private readonly IJSRuntime _js;
        private readonly UserState _userState;
        private const string TOKEN_KEY = "authToken";

        public AuthService(HttpClient http, HttpClient authHttp, IJSRuntime js, UserState userState)
        {
            _http = http; // Authenticated client
            _authHttp = authHttp; // Non-authenticated client for login/register
            _js = js;
            _userState = userState;
        }

        /// <summary>
        /// Verify the current token is valid by calling backend
        /// </summary>
        public async Task<bool> VerifyToken()
        {
            try
            {
                var token = await GetToken();
                if (string.IsNullOrEmpty(token))
                {
                    return false;
                }

                // Call backend verify endpoint with authenticated client
                var response = await _http.GetAsync("/api/Account/verify");
                if (!response.IsSuccessStatusCode)
                {
                    await ClearAuth();
                    return false;
                }

                var data = await response.Content.ReadFromJsonAsync<VerifyResponse>();
                if (data == null || !data.isActive)
                {
                    await ClearAuth();
                    return false;
                }

                // Update user state with verified data
                _userState.SetUser(data.username, data.roles, data.permissions);
                return true;
            }
            catch
            {
                await ClearAuth();
                return false;
            }
        }

        public async Task<bool> Login(string username, string password)
        {
            try
            {
                Console.WriteLine($"[AuthService.Login] Starting login for user: {username}");
                
                // Clear any existing auth first
                await ClearAuth();

                var resp = await _authHttp.PostAsJsonAsync("/api/Account/login", 
                    new { Username = username, Password = password });
                
                Console.WriteLine($"[AuthService.Login] Login response: {resp.StatusCode}");
                
                if (!resp.IsSuccessStatusCode)
                {
                    // Check for specific error codes
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    Console.WriteLine($"[AuthService.Login] Login failed: {errorContent}");
                    // Return false with error - caller should check response
                    return false;
                }

                var obj = await resp.Content.ReadFromJsonAsync<LoginResult>();
                if (obj?.token == null)
                {
                    Console.WriteLine($"[AuthService.Login] No token in response");
                    return false;
                }

                Console.WriteLine($"[AuthService.Login] Got token, storing...");
                // Store token
                await SetToken(obj.token);

                // Update user state with login data
                var roles = obj.roles ?? new List<string>();
                var permissions = obj.permissions ?? new List<string>();
                _userState.SetUser(obj.username ?? username, roles, permissions);
                
                Console.WriteLine($"[AuthService.Login] Login successful for {username}. Roles: {string.Join(",", roles)}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthService.Login] Exception: {ex.Message}");
                await ClearAuth();
                return false;
            }
        }

        public async Task<(bool success, string? message, string? code)> LoginWithDetails(string username, string password)
        {
            try
            {
                // Clear any existing auth first
                await ClearAuth();

                var resp = await _authHttp.PostAsJsonAsync("/api/Account/login", 
                    new { Username = username, Password = password });
                
                if (!resp.IsSuccessStatusCode)
                {
                    try
                    {
                        var errorObj = await resp.Content.ReadFromJsonAsync<ErrorResponse>();
                        return (false, errorObj?.message ?? "Login failed", errorObj?.code);
                    }
                    catch
                    {
                        return (false, "Login failed", null);
                    }
                }

                var obj = await resp.Content.ReadFromJsonAsync<LoginResult>();
                if (obj?.token == null)
                    return (false, "Invalid response from server", null);

                // Store token
                await SetToken(obj.token);

                // Update user state with login data
                var roles = obj.roles ?? new List<string>();
                var permissions = obj.permissions ?? new List<string>();
                _userState.SetUser(obj.username ?? username, roles, permissions);

                return (true, "Login successful", null);
            }
            catch (Exception ex)
            {
                await ClearAuth();
                return (false, $"Login error: {ex.Message}", null);
            }
        }

        public async Task<(bool success, string? message)> Register(string username, string email, string password)
        {
            try
            {
                var resp = await _authHttp.PostAsJsonAsync("/api/Account/register", 
                    new { Username = username, Email = email, Password = password });
                
                if (resp.IsSuccessStatusCode)
                {
                    var result = await resp.Content.ReadFromJsonAsync<RegisterResult>();
                    return (true, result?.message ?? "Registration successful. Please check your email to activate your account.");
                }
                else
                {
                    try
                    {
                        var errorObj = await resp.Content.ReadFromJsonAsync<ErrorResponse>();
                        var errorMessage = errorObj?.message ?? "Registration failed";
                        
                        // Handle validation errors with field-level messages
                        if (errorObj?.errors != null && errorObj.errors.Count > 0)
                        {
                            var fieldErrors = string.Join(", ", errorObj.errors.SelectMany(kvp => kvp.Value ?? Array.Empty<string>()));
                            errorMessage = $"{errorMessage}: {fieldErrors}";
                        }
                        
                        return (false, errorMessage);
                    }
                    catch
                    {
                        var statusCode = (int)resp.StatusCode;
                        var errorMessage = statusCode switch
                        {
                            409 => "Email or username already exists",
                            400 => "Invalid registration data",
                            403 => "Registration not allowed",
                            _ => "Registration failed"
                        };
                        return (false, errorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Registration error: {ex.Message}");
            }
        }

        public async Task<(bool success, string? message)> ActivateAccount(string token)
        {
            try
            {
                var resp = await _authHttp.GetAsync($"/api/Account/activate?token={Uri.EscapeDataString(token)}");
                
                if (resp.IsSuccessStatusCode)
                {
                    var result = await resp.Content.ReadFromJsonAsync<ActivationResult>();
                    return (true, result?.message ?? "Account activated successfully");
                }
                else
                {
                    try
                    {
                        var errorObj = await resp.Content.ReadFromJsonAsync<ErrorResponse>();
                        return (false, errorObj?.message ?? "Activation failed");
                    }
                    catch
                    {
                        return (false, "Activation failed");
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Activation error: {ex.Message}");
            }
        }

        public async Task<(bool success, string? message)> ResendActivationEmail(string email)
        {
            try
            {
                var resp = await _authHttp.PostAsJsonAsync("/api/Account/request-activation-resend",
                    new { Email = email });

                if (resp.IsSuccessStatusCode)
                {
                    var result = await resp.Content.ReadFromJsonAsync<GenericResponse>();
                    return (true, result?.message ?? "Activation email sent");
                }
                else
                {
                    return (false, "Failed to send activation email");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<string?> GetToken()
        {
            try
            {
                var token = await _js.InvokeAsync<string?>("localStorage.getItem", TOKEN_KEY);
                Console.WriteLine($"[AuthService.GetToken] Retrieved token: {(string.IsNullOrEmpty(token) ? "EMPTY/NULL" : "OK (" + token.Length + " chars)")}");
                return token;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthService.GetToken] ERROR: {ex.Message}");
                return null;
            }
        }

        public async Task SetToken(string token)
        {
            try
            {
                Console.WriteLine($"[AuthService.SetToken] Storing token ({token.Length} chars)");
                await _js.InvokeVoidAsync("localStorage.setItem", TOKEN_KEY, token);
                Console.WriteLine($"[AuthService.SetToken] Token stored successfully");
                
                // Verify it was stored
                var verify = await _js.InvokeAsync<string?>("localStorage.getItem", TOKEN_KEY);
                Console.WriteLine($"[AuthService.SetToken] Verification: Token stored and retrievable = {!string.IsNullOrEmpty(verify)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthService.SetToken] ERROR: {ex.Message}");
            }
        }

        public async Task Logout()
        {
            try
            {
                // Try to call backend logout (best effort)
                try
                {
                    await _http.PostAsync("/api/Account/logout", null);
                }
                catch
                {
                    // Ignore backend errors during logout
                }

                // Always clear local auth regardless
                await ClearAuth();
            }
            catch
            {
                // Ensure we always clear local state
                await ClearAuth();
            }
        }

        private async Task ClearAuth()
        {
            try
            {
                await _js.InvokeVoidAsync("localStorage.removeItem", TOKEN_KEY);
            }
            catch
            {
                // Ignore JS interop errors
            }
            _userState.Clear();
        }

        private class LoginResult
        {
            public string? token { get; set; }
            public DateTime? expiration { get; set; }
            public string? username { get; set; }
            public string? userId { get; set; }
            public List<string>? roles { get; set; }
            public List<string>? permissions { get; set; }
        }

        private class VerifyResponse
        {
            public string userId { get; set; } = string.Empty;
            public string username { get; set; } = string.Empty;
            public string email { get; set; } = string.Empty;
            public List<string> roles { get; set; } = new();
            public List<string> permissions { get; set; } = new();
            public bool isActive { get; set; }
        }

        private class ErrorResponse
        {
            public string? message { get; set; }
            public string? code { get; set; }
            public Dictionary<string, string[]>? errors { get; set; }
        }

        private class RegisterResult
        {
            public string? message { get; set; }
            public string? userId { get; set; }
            public bool requiresActivation { get; set; }
            public bool requiresApproval { get; set; }
        }

        private class ActivationResult
        {
            public string? message { get; set; }
            public bool activated { get; set; }
            public bool isApproved { get; set; }
        }

        private class GenericResponse
        {
            public string? message { get; set; }
        }
    }
}
