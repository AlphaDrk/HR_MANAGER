using System.Net.Http.Headers;
using Microsoft.JSInterop;

namespace BlazorApp2.Services
{
    public class AuthHeaderHandler : DelegatingHandler
    {
        private readonly IJSRuntime _js;

        public AuthHeaderHandler(IJSRuntime js)
        {
            _js = js;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                var token = await _js.InvokeAsync<string?>("localStorage.getItem", "authToken");
                if (!string.IsNullOrWhiteSpace(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    Console.WriteLine($"[AuthHeaderHandler] Added Bearer token to request: {request.RequestUri}");
                }
                else
                {
                    Console.WriteLine($"[AuthHeaderHandler] NO TOKEN FOUND - Request will be unauthenticated: {request.RequestUri}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AuthHeaderHandler] ERROR getting token: {ex.Message}");
                // If JS interop fails, continue without auth header
            }
            
            var response = await base.SendAsync(request, cancellationToken);
            
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                Console.WriteLine($"[AuthHeaderHandler] Got 401 Unauthorized for {request.RequestUri}");
                try
                {
                    // Clear invalid token
                    await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
                    Console.WriteLine($"[AuthHeaderHandler] Cleared invalid token from localStorage");
                }
                catch
                {
                    // Ignore JS interop errors
                }
            }
            
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                Console.WriteLine($"[AuthHeaderHandler] Got 403 Forbidden for {request.RequestUri}");
            }
            
            // 403 Forbidden responses are handled by the caller
            // Don't throw exceptions here - let the calling code handle it gracefully
            
            return response;
        }
    }
}
