using Microsoft.EntityFrameworkCore;
using NeologicApi.Data;
using NeologicApi.Models;

namespace NeologicApi.Services;

public class GlobalSettingService : IGlobalSettingService
{
    private const string KeyTradingPaused = "TradingPaused";
    private readonly AppDbContext _db;

    public GlobalSettingService(AppDbContext db) => _db = db;

    public async Task<bool> IsTradingPausedAsync()
    {
        var row = await _db.GlobalSettings.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Key == KeyTradingPaused);
        return string.Equals(row?.Value, "true", StringComparison.OrdinalIgnoreCase);
    }

    public async Task SetTradingPausedAsync(bool paused)
    {
        var row = await _db.GlobalSettings.FirstOrDefaultAsync(s => s.Key == KeyTradingPaused);
        var value = paused ? "true" : "false";
        if (row == null)
        {
            _db.GlobalSettings.Add(new GlobalSetting { Key = KeyTradingPaused, Value = value, UpdatedAt = DateTime.UtcNow });
        }
        else
        {
            row.Value = value;
            row.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
    }
}
