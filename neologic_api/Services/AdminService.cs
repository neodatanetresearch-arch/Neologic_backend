using Microsoft.EntityFrameworkCore;
using NeologicApi.Data;
using NeologicApi.Models;
using NeologicApi.Models.DTOs;

namespace NeologicApi.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _db;
    private readonly IAuditLogService _audit;
    private readonly IGlobalSettingService _globalSetting;

    public AdminService(AppDbContext db, IAuditLogService audit, IGlobalSettingService globalSetting)
    {
        _db = db;
        _audit = audit;
        _globalSetting = globalSetting;
    }

    public async Task<List<AdminUserListItem>> GetUsersAsync(int page = 1, int pageSize = 50)
    {
        var list = await _db.Users.AsNoTracking()
            .OrderBy(u => u.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new AdminUserListItem
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                Role = u.Role.ToString(),
                IsActive = u.IsActive,
                SubscriptionEndDate = u.SubscriptionEndDate,
                BotEnabled = u.BotEnabled,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            })
            .ToListAsync();
        return list;
    }

    public async Task<bool> ActivateUserAsync(int adminId, int targetUserId)
    {
        var user = await _db.Users.FindAsync(targetUserId);
        if (user == null) return false;
        user.IsActive = true;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(adminId, "ActivateUser", targetUserId, $"User {targetUserId} activated.");
        return true;
    }

    public async Task<bool> DisableUserAsync(int adminId, int targetUserId)
    {
        var user = await _db.Users.FindAsync(targetUserId);
        if (user == null) return false;
        user.IsActive = false;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(adminId, "DisableUser", targetUserId, $"User {targetUserId} disabled.");
        return true;
    }

    public async Task<bool> UpdateUserSubscriptionAsync(int adminId, int targetUserId, DateTime? subscriptionEndDate)
    {
        var user = await _db.Users.FindAsync(targetUserId);
        if (user == null) return false;
        user.SubscriptionEndDate = subscriptionEndDate;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(adminId, "UpdateSubscription", targetUserId,
            $"SubscriptionEndDate set to {subscriptionEndDate:O}");
        return true;
    }

    public async Task<GlobalTradingStatusDto> GetTradingStatusAsync()
    {
        var paused = await _globalSetting.IsTradingPausedAsync();
        return new GlobalTradingStatusDto { TradingPaused = paused };
    }

    public async Task SetTradingPausedAsync(int adminId, bool paused)
    {
        await _globalSetting.SetTradingPausedAsync(paused);
        await _audit.LogAsync(adminId, paused ? "TradingPaused" : "TradingResumed", null, $"Global trading {(paused ? "paused" : "resumed")}.");
    }

    public async Task<int> SetAllUsersSubscriptionAsync(int adminId, DateTime subscriptionEndDate)
    {
        var count = await _db.Users
            .Where(u => u.Role != UserRole.Admin)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.SubscriptionEndDate, subscriptionEndDate));

        await _audit.LogAsync(adminId, "BulkSubscriptionUpdate", null,
            $"Set SubscriptionEndDate to {subscriptionEndDate:O} for {count} non-admin user(s).");
        return count;
    }

    public async Task<bool> IsAdminAsync(int userId)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        return user?.Role == UserRole.Admin;
    }
}
