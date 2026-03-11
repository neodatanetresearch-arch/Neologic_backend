using NeologicApi.Models.DTOs;

namespace NeologicApi.Services;

public interface ISupportTicketService
{
    Task<SupportTicketDto> CreateAsync(int userId, CreateTicketRequest request);
    Task<List<SupportTicketListItemDto>> GetMyTicketsAsync(int userId);
    Task<SupportTicketDto?> GetByIdForUserAsync(int userId, long ticketId);
    Task<SupportTicketDto> AddReplyAsync(int userId, long ticketId, string body, bool isStaffReply);
    Task<List<SupportTicketListItemDto>> GetAllForAdminAsync(string? status = null, int? userId = null, int page = 1, int pageSize = 50);
    Task<SupportTicketDto?> GetByIdForAdminAsync(long ticketId);
    Task<bool> UpdateStatusAsync(long ticketId, string status);
}
