using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NeologicApi.Models;

public class BotSession
{
    [Key]
    public int Id { get; set; }
    public int UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
    [Required, MaxLength(20)]
    public string Symbol { get; set; } = string.Empty;
    [Required, MaxLength(10)]
    public string Timeframe { get; set; } = string.Empty;
    public bool IsRunning { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StoppedAt { get; set; }
}
