using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeologicApi.Constants;
using NeologicApi.Models;
using NeologicApi.Models.DTOs;
using NeologicApi.Data;
using NeologicApi.Services;

namespace NeologicApi.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IAuditLogService _auditLogService;
    private readonly INotificationService _notificationService;
    private readonly ISupportTicketService _supportTicketService;
    private readonly AppDbContext _db;

    public AdminController(IAdminService adminService, IAuditLogService auditLogService, INotificationService notificationService, ISupportTicketService supportTicketService, AppDbContext db)
    {
        _adminService = adminService;
        _auditLogService = auditLogService;
        _notificationService = notificationService;
        _supportTicketService = supportTicketService;
        _db = db;
    }

    private int GetAdminId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    /// <summary>Get all users (paginated).</summary>
    [HttpGet("users")]
    public async Task<ActionResult<List<AdminUserListItem>>> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var list = await _adminService.GetUsersAsync(page, Math.Clamp(pageSize, 1, 100));
        return Ok(list);
    }

    /// <summary>Activate a user.</summary>
    [HttpPost("users/{userId:int}/activate")]
    public async Task<ActionResult> ActivateUser(int userId)
    {
        var ok = await _adminService.ActivateUserAsync(GetAdminId(), userId);
        return ok ? NoContent() : NotFound(new { message = "User not found" });
    }

    /// <summary>Disable a user.</summary>
    [HttpPost("users/{userId:int}/disable")]
    public async Task<ActionResult> DisableUser(int userId)
    {
        var ok = await _adminService.DisableUserAsync(GetAdminId(), userId);
        return ok ? NoContent() : NotFound(new { message = "User not found" });
    }

    /// <summary>Update a user's subscription end date.</summary>
    [HttpPut("users/{userId:int}/subscription")]
    public async Task<ActionResult> UpdateSubscription(int userId, [FromBody] AdminUpdateSubscriptionRequest request)
    {
        var ok = await _adminService.UpdateUserSubscriptionAsync(GetAdminId(), userId, request.SubscriptionEndDate);
        return ok ? NoContent() : NotFound(new { message = "User not found" });
    }

    /// <summary>Set subscription end date for ALL non-admin users.</summary>
    [HttpPost("subscription/bulk")]
    public async Task<ActionResult> BulkUpdateSubscription([FromBody] BulkSubscriptionRequest request)
    {
        var count = await _adminService.SetAllUsersSubscriptionAsync(GetAdminId(), request.SubscriptionEndDate);
        return Ok(new { message = $"Subscription updated for {count} user(s).", count });
    }

    /// <summary>Get audit logs (paginated).</summary>
    [HttpGet("audit-logs")]
    public async Task<ActionResult<List<AuditLogEntryDto>>> GetAuditLogs(
        [FromQuery] int? adminId = null,
        [FromQuery] int? targetUserId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var list = await _auditLogService.GetLogsAsync(adminId, targetUserId, page, Math.Clamp(pageSize, 1, 100));
        return Ok(list);
    }

    /// <summary>Get global trading status (paused or not).</summary>
    [HttpGet("trading/status")]
    public async Task<ActionResult<GlobalTradingStatusDto>> GetTradingStatus()
    {
        return Ok(await _adminService.GetTradingStatusAsync());
    }

    /// <summary>Pause trading globally.</summary>
    [HttpPost("trading/pause")]
    public async Task<ActionResult> PauseTrading()
    {
        await _adminService.SetTradingPausedAsync(GetAdminId(), true);
        return NoContent();
    }

    /// <summary>Resume trading globally.</summary>
    [HttpPost("trading/resume")]
    public async Task<ActionResult> ResumeTrading()
    {
        await _adminService.SetTradingPausedAsync(GetAdminId(), false);
        return NoContent();
    }

    /// <summary>Get active bot sessions and recent trades (admin view).</summary>
    [HttpGet("active-bots")]
    public async Task<ActionResult<object>> GetActiveBots()
    {
        var sessions = await _db.BotSessions.AsNoTracking()
            .Where(s => s.IsRunning)
            .Select(s => new { s.UserId, s.Symbol, s.Timeframe, s.StartedAt })
            .ToListAsync();
        var openTrades = await _db.Trades.AsNoTracking()
            .Where(t => t.Status == "OPEN")
            .OrderByDescending(t => t.CreatedAt)
            .Take(100)
            .Select(t => new { t.Id, t.UserId, t.Symbol, t.Side, t.EntryPrice, t.Quantity, t.CreatedAt })
            .ToListAsync();
        return Ok(new { activeSessions = sessions, openTrades });
    }

    /// <summary>Placeholder: send system announcement (e.g. future in-app or email).</summary>
    [HttpPost("announcements")]
    public async Task<ActionResult> SendAnnouncement([FromBody] SystemAnnouncementRequest request)
    {
        await _auditLogService.LogAsync(GetAdminId(), "SystemAnnouncement", null, request.Message ?? "(no message)");
        return Accepted(new { message = "Announcement logged. Integrate with your notification channel (email/push) as needed." });
    }

    /// <summary>Send a notification to one user or all users. Users receive it in their notification bell (and via SignalR if connected).</summary>
    [HttpPost("notifications/send")]
    public async Task<ActionResult<object>> SendNotification([FromBody] SendNotificationRequest request)
    {
        if (request.TargetUserId.HasValue)
        {
            var user = await _db.Users.FindAsync(request.TargetUserId.Value);
            if (user == null) return NotFound(new { message = "User not found" });
            await _notificationService.CreateAsync(request.TargetUserId.Value, request.Type, request.Title, request.Message);
            await _auditLogService.LogAsync(GetAdminId(), "SendNotification", request.TargetUserId.Value, $"Notification: {request.Title}");
            return Ok(new { message = "Notification sent.", recipientCount = 1 });
        }
        var count = await _notificationService.CreateForAllUsersAsync(request.Type, request.Title, request.Message);
        await _auditLogService.LogAsync(GetAdminId(), "SendNotificationToAll", null, $"Notification to all: {request.Title} ({count} users)");
        return Ok(new { message = "Notification sent to all users.", recipientCount = count });
    }

    /// <summary>Get all support tickets (optional filter by status or userId).</summary>
    [HttpGet("support-tickets")]
    public async Task<ActionResult<List<SupportTicketListItemDto>>> GetSupportTickets(
        [FromQuery] string? status = null,
        [FromQuery] int? userId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var list = await _supportTicketService.GetAllForAdminAsync(status, userId, page, Math.Clamp(pageSize, 1, 100));
        return Ok(list);
    }

    /// <summary>Update a support ticket status.</summary>
    [HttpPut("support-tickets/{ticketId:long}/status")]
    public async Task<ActionResult> UpdateTicketStatus(long ticketId, [FromBody] UpdateTicketStatusRequest request)
    {
        var ok = await _supportTicketService.UpdateStatusAsync(ticketId, request.Status);
        return ok ? NoContent() : NotFound(new { message = "Ticket not found" });
    }
}
