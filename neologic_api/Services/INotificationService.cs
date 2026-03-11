using NeologicApi.Models;

namespace NeologicApi.Services;

public interface INotificationService
{
    Task<Notification> CreateAsync(int userId, string type, string title, string? message = null);
    /// <summary>Send a notification to all non-admin users (e.g. admin announcements).</summary>
    Task<int> CreateForAllUsersAsync(string type, string title, string? message = null);
    Task<List<Notification>> GetUserNotificationsAsync(int userId, int limit = 20);
    Task<int> GetUnreadCountAsync(int userId);
    Task MarkAsReadAsync(int userId, long notificationId);
    Task MarkAllReadAsync(int userId);
}
