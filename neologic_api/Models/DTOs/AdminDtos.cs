using System.ComponentModel.DataAnnotations;
using NeologicApi.Models;

namespace NeologicApi.Models.DTOs;

public class AdminUserListItem
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public bool IsActive { get; set; }
    public DateTime? SubscriptionEndDate { get; set; }
    public bool BotEnabled { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

public class AdminUpdateSubscriptionRequest
{
    public DateTime? SubscriptionEndDate { get; set; }
}

public class BulkSubscriptionRequest
{
    public DateTime SubscriptionEndDate { get; set; }
}

public class AuditLogEntryDto
{
    public long Id { get; set; }
    public int AdminId { get; set; }
    public string Action { get; set; } = string.Empty;
    public int? TargetUserId { get; set; }
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; }
}

public class GlobalTradingStatusDto
{
    public bool TradingPaused { get; set; }
}

public class SystemAnnouncementRequest
{
    [MaxLength(500)]
    public string? Message { get; set; }
}

public class SendNotificationRequest
{
    /// <summary>If null, send to all non-admin users; otherwise send to this user only.</summary>
    public int? TargetUserId { get; set; }
    [Required, MaxLength(50)]
    public string Type { get; set; } = "info";
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? Message { get; set; }
}
