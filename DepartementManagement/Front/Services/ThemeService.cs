using Microsoft.JSInterop;

namespace BlazorApp2.Services
{
    public class ThemeService
    {
        private readonly IJSRuntime _jsRuntime;
        private bool _isDarkMode = true; // Default to dark mode
        public event Action? OnThemeChanged;

        public ThemeService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public bool IsDarkMode => _isDarkMode;

        public async Task InitializeAsync()
        {
            try
            {
                // Try to get saved theme from localStorage
                var savedTheme = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "theme");
                
                if (!string.IsNullOrEmpty(savedTheme))
                {
                    _isDarkMode = savedTheme == "dark";
                }
                // Default to dark mode if no saved preference

                await ApplyThemeAsync();
            }
            catch
            {
                // If localStorage fails (e.g., during prerendering), use default
                _isDarkMode = true;
            }
        }

        public async Task ToggleThemeAsync()
        {
            _isDarkMode = !_isDarkMode;
            await ApplyThemeAsync();
            await SaveThemeAsync();
            OnThemeChanged?.Invoke();
        }

        private async Task ApplyThemeAsync()
        {
            try
            {
                var theme = _isDarkMode ? "dark" : "light";
                await _jsRuntime.InvokeVoidAsync("eval", $"document.documentElement.setAttribute('data-mode', '{theme}')");
            }
            catch
            {
                // Ignore errors during prerendering
            }
        }

        private async Task SaveThemeAsync()
        {
            try
            {
                var theme = _isDarkMode ? "dark" : "light";
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "theme", theme);
            }
            catch
            {
                // Ignore errors if localStorage is not available
            }
        }
    }
}
