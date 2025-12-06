using System;

namespace BlazorApp2.Services
{
    public class GlobalSearchService
    {
        private string _searchTerm = string.Empty;

        public string SearchTerm => _searchTerm;

        public event Action<string>? OnSearchChanged;

        public void SetSearchTerm(string? term)
        {
            term ??= string.Empty;
            if (string.Equals(_searchTerm, term, StringComparison.Ordinal))
            {
                return;
            }

            _searchTerm = term;
            OnSearchChanged?.Invoke(_searchTerm);
        }

        public void Clear() => SetSearchTerm(string.Empty);
    }
}
