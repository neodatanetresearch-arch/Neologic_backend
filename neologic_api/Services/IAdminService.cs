using NeologicApi.Models.DTOs;

namespace NeologicApi.Services;

public interface IAdminService
{
    Task<List<AdminUserListItem>> GetUsersAsync(int page = 1, int pageSize = 50);
    Task<bool> ActivateUserAsync(int adminId, int targetUserId);
    Task<bool> DisableUserAsync(int adminId, int targetUserId);
    Task<bool> UpdateUserSubscriptionAsync(int adminId, int targetUserId, DateTime? subscriptionEndDate);
    Task<GlobalTradingStatusDto> GetTradingStatusAsync();
    Task SetTradingPausedAsync(int adminId, bool paused);
    Task<int> SetAllUsersSubscriptionAsync(int adminId, DateTime subscriptionEndDate);
    Task<bool> IsAdminAsync(int userId);
}
