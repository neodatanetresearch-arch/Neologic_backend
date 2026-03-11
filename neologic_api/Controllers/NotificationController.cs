using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeologicApi.Services;

namespace NeologicApi.Controllers;

[Authorize(Roles = "User,Admin")]
[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationController(INotificationService notificationService) => _notificationService = notificationService;

    [HttpGet]
    public async Task<ActionResult> GetNotifications([FromQuery] int limit = 20)
    {
        var list = await _notificationService.GetUserNotificationsAsync(GetUserId(), Math.Clamp(limit, 1, 100));
        var unread = await _notificationService.GetUnreadCountAsync(GetUserId());
        return Ok(new { notifications = list, unreadCount = unread });
    }

    [HttpPost("{id:long}/read")]
    public async Task<ActionResult> MarkAsRead(long id)
    {
        await _notificationService.MarkAsReadAsync(GetUserId(), id);
        return NoContent();
    }

    [HttpPost("read-all")]
    public async Task<ActionResult> MarkAllRead()
    {
        await _notificationService.MarkAllReadAsync(GetUserId());
        return NoContent();
    }

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
}
