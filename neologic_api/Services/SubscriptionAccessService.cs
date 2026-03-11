using Microsoft.EntityFrameworkCore;
using NeologicApi.Constants;
using NeologicApi.Data;
using NeologicApi.Models;

namespace NeologicApi.Services;

public class SubscriptionAccessService : ISubscriptionAccessService
{
    private readonly AppDbContext _db;

    public SubscriptionAccessService(AppDbContext db) => _db = db;

    public async Task<bool> CanAccessAsync(int userId)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return false;
        if (user.Role == UserRole.Admin) return true;
        if (!user.IsActive) return false;
        if (user.SubscriptionEndDate == null) return true;
        return user.SubscriptionEndDate.Value > DateTime.UtcNow;
    }
}
