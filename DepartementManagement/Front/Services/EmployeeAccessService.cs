using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    /// <summary>
    /// Service to resolve current user's employee ID and department
    /// Critical for data-level access control
    /// </summary>
    public interface IEmployeeAccessService
    {
        Task<int?> GetCurrentEmployeeIdAsync();
        Task<int?> GetCurrentDepartmentIdAsync();
        Task<Employee?> GetCurrentEmployeeAsync();
    }

    public class EmployeeAccessService : IEmployeeAccessService
    {
        private readonly HttpClient _httpClient;
        private readonly UserState _userState;
        private int? _cachedEmployeeId;
        private int? _cachedDepartmentId;
        private Employee? _cachedEmployee;

        public EmployeeAccessService(HttpClient httpClient, UserState userState)
        {
            _httpClient = httpClient;
            _userState = userState;
        }

        public async Task<int?> GetCurrentEmployeeIdAsync()
        {
            if (_cachedEmployeeId.HasValue)
                return _cachedEmployeeId;

            var employee = await GetCurrentEmployeeAsync();
            _cachedEmployeeId = employee?.EmployeeId;
            return _cachedEmployeeId;
        }

        public async Task<int?> GetCurrentDepartmentIdAsync()
        {
            if (_cachedDepartmentId.HasValue)
                return _cachedDepartmentId;

            var employee = await GetCurrentEmployeeAsync();
            _cachedDepartmentId = employee?.DepartmentId;
            return _cachedDepartmentId;
        }

        public async Task<Employee?> GetCurrentEmployeeAsync()
        {
            if (_cachedEmployee != null)
                return _cachedEmployee;

            if (!_userState.IsAuthenticated || string.IsNullOrEmpty(_userState.Username))
                return null;

            try
            {
                // Call backend API to get employee by username
                var response = await _httpClient.GetAsync($"api/Employee/by-username/{_userState.Username}");
                if (response.IsSuccessStatusCode)
                {
                    _cachedEmployee = await response.Content.ReadFromJsonAsync<Employee>();
                    return _cachedEmployee;
                }
            }
            catch
            {
                // If API call fails, return null
                return null;
            }

            return null;
        }

        /// <summary>
        /// Clear cached data when user logs out or changes
        /// </summary>
        public void ClearCache()
        {
            _cachedEmployeeId = null;
            _cachedDepartmentId = null;
            _cachedEmployee = null;
        }
    }
}
