using Microsoft.EntityFrameworkCore;
using NeologicApi.Data;
using NeologicApi.Models;
using NeologicApi.Models.DTOs;

namespace NeologicApi.Services;

public class SupportTicketService : ISupportTicketService
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notificationService;

    public SupportTicketService(AppDbContext db, INotificationService notificationService)
    {
        _db = db;
        _notificationService = notificationService;
    }

    public async Task<SupportTicketDto> CreateAsync(int userId, CreateTicketRequest request)
    {
        var ticket = new SupportTicket
        {
            UserId = userId,
            Subject = request.Subject,
            Body = request.Body,
            Priority = request.Priority ?? "Normal",
            Status = "Open",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.SupportTickets.Add(ticket);
        await _db.SaveChangesAsync();
        return await MapToDtoAsync(ticket);
    }

    public async Task<List<SupportTicketListItemDto>> GetMyTicketsAsync(int userId)
    {
        return await _db.SupportTickets
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new SupportTicketListItemDto
            {
                Id = t.Id,
                UserId = t.UserId,
                Subject = t.Subject,
                Status = t.Status,
                Priority = t.Priority,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<SupportTicketDto?> GetByIdForUserAsync(int userId, long ticketId)
    {
        var ticket = await _db.SupportTickets
            .Include(t => t.Replies.OrderBy(r => r.CreatedAt))
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.UserId == userId);
        return ticket == null ? null : await MapToDtoAsync(ticket);
    }

    public async Task<SupportTicketDto> AddReplyAsync(int userId, long ticketId, string body, bool isStaffReply)
    {
        var ticket = await _db.SupportTickets.Include(t => t.Replies).FirstOrDefaultAsync(t => t.Id == ticketId);
        if (ticket == null) throw new InvalidOperationException("Ticket not found.");
        if (!isStaffReply && ticket.UserId != userId) throw new UnauthorizedAccessException("Not your ticket.");
        var reply = new TicketReply
        {
            TicketId = ticketId,
            UserId = userId,
            IsStaffReply = isStaffReply,
            Body = body,
            CreatedAt = DateTime.UtcNow
        };
        _db.TicketReplies.Add(reply);
        ticket.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        if (isStaffReply)
            await _notificationService.CreateAsync(ticket.UserId, "support", "Support reply", $"New reply on ticket: {ticket.Subject}");
        return (await MapToDtoAsync(ticket))!;
    }

    public async Task<List<SupportTicketListItemDto>> GetAllForAdminAsync(string? status = null, int? userId = null, int page = 1, int pageSize = 50)
    {
        var q = _db.SupportTickets.AsNoTracking().Include(t => t.User).AsQueryable();
        if (!string.IsNullOrEmpty(status)) q = q.Where(t => t.Status == status);
        if (userId.HasValue) q = q.Where(t => t.UserId == userId.Value);
        return await q
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new SupportTicketListItemDto
            {
                Id = t.Id,
                UserId = t.UserId,
                UserName = t.User.FullName,
                UserEmail = t.User.Email,
                Subject = t.Subject,
                Status = t.Status,
                Priority = t.Priority,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<SupportTicketDto?> GetByIdForAdminAsync(long ticketId)
    {
        var ticket = await _db.SupportTickets
            .Include(t => t.User)
            .Include(t => t.Replies.OrderBy(r => r.CreatedAt))
            .FirstOrDefaultAsync(t => t.Id == ticketId);
        return ticket == null ? null : await MapToDtoAsync(ticket);
    }

    public async Task<bool> UpdateStatusAsync(long ticketId, string status)
    {
        var ticket = await _db.SupportTickets.FindAsync(ticketId);
        if (ticket == null) return false;
        ticket.Status = status;
        ticket.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    private async Task<SupportTicketDto> MapToDtoAsync(SupportTicket ticket)
    {
        await _db.Entry(ticket).Reference(t => t.User).LoadAsync();
        await _db.Entry(ticket).Collection(t => t.Replies).Query().OrderBy(r => r.CreatedAt).LoadAsync();
        return new SupportTicketDto
        {
            Id = ticket.Id,
            UserId = ticket.UserId,
            UserName = ticket.User?.FullName,
            UserEmail = ticket.User?.Email,
            Subject = ticket.Subject,
            Body = ticket.Body,
            Status = ticket.Status,
            Priority = ticket.Priority,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            Replies = ticket.Replies.Select(r => new TicketReplyDto
            {
                Id = r.Id,
                TicketId = r.TicketId,
                UserId = r.UserId,
                IsStaffReply = r.IsStaffReply,
                Body = r.Body,
                CreatedAt = r.CreatedAt
            }).ToList()
        };
    }
}
