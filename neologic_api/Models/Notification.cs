using System.ComponentModel.DataAnnotations;

namespace NeologicApi.Models;

public class Notification
{
    [Key]
    public long Id { get; set; }
    public int UserId { get; set; }
    [Required, MaxLength(50)]
    public string Type { get; set; } = "info";
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? Message { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class ChatMessage
{
    [Key]
    public long Id { get; set; }
    public int UserId { get; set; }
    [Required, MaxLength(2000)]
    public string Content { get; set; } = string.Empty;
    public bool IsFromBot { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
