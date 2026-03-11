using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NeologicApi.Data;
using NeologicApi.Hubs;
using NeologicApi.Models;

namespace NeologicApi.Services;

public class NotificationService : INotificationService
{
    private readonly AppDbContext _db;
    private readonly IHubContext<TradingHub> _hub;

    public NotificationService(AppDbContext db, IHubContext<TradingHub> hub)
    {
        _db = db;
        _hub = hub;
    }

    public async Task<int> CreateForAllUsersAsync(string type, string title, string? message = null)
    {
        var userIds = await _db.Users
            .Where(u => u.Role == UserRole.User && u.IsActive)
            .Select(u => u.Id)
            .ToListAsync();
        foreach (var userId in userIds)
        {
            var notification = new Notification
            {
                UserId = userId,
                Type = type,
                Title = title,
                Message = message,
                CreatedAt = DateTime.UtcNow
            };
            _db.Notifications.Add(notification);
            await _db.SaveChangesAsync();
            await _hub.Clients.Group($"user_{userId}").SendAsync("Notification", new
            {
                notification.Id,
                notification.Type,
                notification.Title,
                notification.Message,
                notification.CreatedAt
            });
        }
        return userIds.Count;
    }

    public async Task<Notification> CreateAsync(int userId, string type, string title, string? message = null)
    {
        var notification = new Notification
        {
            UserId = userId,
            Type = type,
            Title = title,
            Message = message,
            CreatedAt = DateTime.UtcNow
        };
        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync();

        await _hub.Clients.Group($"user_{userId}").SendAsync("Notification", new
        {
            notification.Id,
            notification.Type,
            notification.Title,
            notification.Message,
            notification.CreatedAt
        });

        return notification;
    }

    public async Task<List<Notification>> GetUserNotificationsAsync(int userId, int limit = 20)
    {
        return await _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        return await _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task MarkAsReadAsync(int userId, long notificationId)
    {
        var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == notificationId && x.UserId == userId);
        if (n != null) { n.IsRead = true; await _db.SaveChangesAsync(); }
    }

    public async Task MarkAllReadAsync(int userId)
    {
        await _db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
    }
}
