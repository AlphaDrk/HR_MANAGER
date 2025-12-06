using BlazorApp2.Models;
using System.Net.Http.Json;

namespace BlazorApp2.Services
{
    public class NotificationServices : INotificationServices
    {
        private readonly HttpClient _http;
        public NotificationServices(HttpClient http) { _http = http; }

        public async Task<Notification> CreateNotification(Notification n)
        {
            var resp = await _http.PostAsJsonAsync("/api/Notifications", n);
            resp.EnsureSuccessStatusCode();
            var r = await resp.Content.ReadFromJsonAsync<Notification>();
            return r ?? throw new Exception("Failed to deserialize created notification");
        }

        public async Task<bool> MarkAsRead(int id)
        {
            try
            {
                var resp = await _http.PutAsync($"/api/Notifications/{id}/read", null);
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to mark notification #{id} as read. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to mark notification #{id} as read: {errorContent}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error marking notification #{id} as read: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteNotification(int id)
        {
            try
            {
                var resp = await _http.DeleteAsync($"/api/Notifications/{id}");
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    var errorMessage = string.IsNullOrWhiteSpace(errorContent)
                        ? $"Failed to delete notification #{id}. Status: {(int)resp.StatusCode} {resp.ReasonPhrase}"
                        : $"Failed to delete notification #{id}: {errorContent}";
                    throw new HttpRequestException(errorMessage);
                }
                return true;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Error deleting notification #{id}: {ex.Message}", ex);
            }
        }

        public async Task<Notification> GetNotification(int id)
        {
            var resp = await _http.GetFromJsonAsync<Notification>($"/api/Notifications/{id}");
            if (resp == null) throw new Exception("Notification not found");
            return resp;
        }

        public async Task<List<Notification>> GetNotifications(int? employeeId = null, bool unreadOnly = false)
        {
            var url = "/api/Notifications?";
            if (employeeId.HasValue)
                url += $"employeeId={employeeId.Value}&";
            if (unreadOnly)
                url += "unreadOnly=true";
            
            var list = await _http.GetFromJsonAsync<List<Notification>>(url.TrimEnd('&', '?'));
            return list ?? new List<Notification>();
        }

        public async Task<int> GetUnreadCount(int? employeeId = null)
        {
            var notifications = await GetNotifications(employeeId, unreadOnly: true);
            return notifications.Count;
        }
    }
}

