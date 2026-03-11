using System.ComponentModel.DataAnnotations;

namespace NeologicApi.Models;

public class AuditLog
{
    [Key]
    public long Id { get; set; }
    public int AdminId { get; set; }
    [Required, MaxLength(64)]
    public string Action { get; set; } = string.Empty;
    public int? TargetUserId { get; set; }
    [MaxLength(2000)]
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
