using Microsoft.EntityFrameworkCore;
using NeologicApi.Data;
using NeologicApi.Models;
using NeologicApi.Models.DTOs;

namespace NeologicApi.Services;

public class AuditLogService : IAuditLogService
{
    private readonly AppDbContext _db;

    public AuditLogService(AppDbContext db) => _db = db;

    public async Task LogAsync(int adminId, string action, int? targetUserId, string? details = null)
    {
        _db.AuditLogs.Add(new AuditLog
        {
            AdminId = adminId,
            Action = action,
            TargetUserId = targetUserId,
            Details = details?.Length > 2000 ? details[..2000] : details,
            Timestamp = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
    }

    public async Task<List<AuditLogEntryDto>> GetLogsAsync(int? adminId = null, int? targetUserId = null, int page = 1, int pageSize = 50)
    {
        IQueryable<AuditLog> query = _db.AuditLogs.AsNoTracking().OrderByDescending(a => a.Timestamp);
        if (adminId.HasValue) query = query.Where(a => a.AdminId == adminId.Value);
        if (targetUserId.HasValue) query = query.Where(a => a.TargetUserId == targetUserId.Value);
        var list = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return list.Select(a => new AuditLogEntryDto
        {
            Id = a.Id,
            AdminId = a.AdminId,
            Action = a.Action,
            TargetUserId = a.TargetUserId,
            Details = a.Details,
            Timestamp = a.Timestamp
        }).ToList();
    }
}
