using NeologicApi.Models.DTOs;

namespace NeologicApi.Services;

public interface IAuditLogService
{
    Task LogAsync(int adminId, string action, int? targetUserId, string? details = null);
    Task<List<AuditLogEntryDto>> GetLogsAsync(int? adminId = null, int? targetUserId = null, int page = 1, int pageSize = 50);
}
