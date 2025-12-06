using System;

namespace BlazorApp2.Services
{
    public class LayoutState
    {
        private bool _sidebarCollapsed;
        private bool _darkMode = false; // Default to light theme
        private bool _mobileSidebarOpen;
        private bool _initialized;
        private string _globalSearch = string.Empty;

        public bool IsSidebarCollapsed => _sidebarCollapsed;
        public bool IsDarkMode => _darkMode;
        public bool IsMobileSidebarOpen => _mobileSidebarOpen;
        public bool IsInitialized => _initialized;
        public string GlobalSearchTerm => _globalSearch;

        public event Action? OnChange;

        public void Initialize(LayoutPreferences preferences)
        {
            _sidebarCollapsed = preferences.SidebarCollapsed ?? _sidebarCollapsed;
            _darkMode = preferences.DarkMode ?? _darkMode;
            _globalSearch = preferences.GlobalSearch ?? _globalSearch;
            _initialized = true;
            NotifyStateChanged();
        }

        public LayoutPreferenceSnapshot Snapshot() => new LayoutPreferenceSnapshot(_sidebarCollapsed, _darkMode, _globalSearch);

        public void ToggleSidebarCollapsed()
        {
            _sidebarCollapsed = !_sidebarCollapsed;
            NotifyStateChanged();
        }

        public void SetSidebarCollapsed(bool collapsed)
        {
            if (_sidebarCollapsed != collapsed)
            {
                _sidebarCollapsed = collapsed;
                NotifyStateChanged();
            }
        }

        public void ToggleMobileSidebar(bool? value = null)
        {
            var target = value ?? !_mobileSidebarOpen;
            if (_mobileSidebarOpen != target)
            {
                _mobileSidebarOpen = target;
                NotifyStateChanged();
            }
        }

        public void ToggleDarkMode()
        {
            _darkMode = !_darkMode;
            NotifyStateChanged();
        }

        public void SetGlobalSearch(string value)
        {
            value ??= string.Empty;
            if (!string.Equals(_globalSearch, value, StringComparison.Ordinal))
            {
                _globalSearch = value;
                NotifyStateChanged();
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();

        public class LayoutPreferences
        {
            public bool? SidebarCollapsed { get; set; }
            public bool? DarkMode { get; set; }
            public string? GlobalSearch { get; set; }
        }

        public record LayoutPreferenceSnapshot(bool SidebarCollapsed, bool DarkMode, string GlobalSearch);
    }
}
