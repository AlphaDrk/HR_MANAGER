using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface INotificationServices
    {
        Task<List<Notification>> GetNotifications(int? employeeId = null, bool unreadOnly = false);
        Task<Notification> GetNotification(int id);
        Task<Notification> CreateNotification(Notification notification);
        Task<bool> MarkAsRead(int id);
        Task<bool> DeleteNotification(int id);
        Task<int> GetUnreadCount(int? employeeId = null);
    }
}

