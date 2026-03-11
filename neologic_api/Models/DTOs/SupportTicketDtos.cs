using System.ComponentModel.DataAnnotations;

namespace NeologicApi.Models.DTOs;

public class CreateTicketRequest
{
    [Required, MaxLength(200)]
    public string Subject { get; set; } = string.Empty;
    [Required]
    public string Body { get; set; } = string.Empty;
    [MaxLength(20)]
    public string Priority { get; set; } = "Normal";
}

public class AddReplyRequest
{
    [Required]
    public string Body { get; set; } = string.Empty;
}

public class UpdateTicketStatusRequest
{
    [Required, MaxLength(20)]
    public string Status { get; set; } = string.Empty; // Open, InProgress, Resolved, Closed
}

public class TicketReplyDto
{
    public long Id { get; set; }
    public long TicketId { get; set; }
    public int UserId { get; set; }
    public bool IsStaffReply { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class SupportTicketDto
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<TicketReplyDto> Replies { get; set; } = new();
}

public class SupportTicketListItemDto
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
