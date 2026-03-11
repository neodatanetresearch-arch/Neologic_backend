using System.ComponentModel.DataAnnotations;

namespace NeologicApi.Models;

public class SupportTicket
{
    [Key]
    public long Id { get; set; }
    public int UserId { get; set; }
    [Required, MaxLength(200)]
    public string Subject { get; set; } = string.Empty;
    [Required]
    public string Body { get; set; } = string.Empty;
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Open"; // Open, InProgress, Resolved, Closed
    [MaxLength(20)]
    public string Priority { get; set; } = "Normal"; // Low, Normal, High
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public ICollection<TicketReply> Replies { get; set; } = new List<TicketReply>();
}

public class TicketReply
{
    [Key]
    public long Id { get; set; }
    public long TicketId { get; set; }
    public int UserId { get; set; }
    public bool IsStaffReply { get; set; }
    [Required]
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public SupportTicket Ticket { get; set; } = null!;
}
