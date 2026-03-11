using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeologicApi.Models.DTOs;
using NeologicApi.Services;

namespace NeologicApi.Controllers;

[Authorize(Roles = "User,Admin")]
[ApiController]
[Route("api/support-ticket")]
public class SupportTicketController : ControllerBase
{
    private readonly ISupportTicketService _ticketService;

    public SupportTicketController(ISupportTicketService ticketService) => _ticketService = ticketService;

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
    private bool IsAdmin() => User.IsInRole("Admin");

    [HttpPost]
    public async Task<ActionResult<SupportTicketDto>> Create([FromBody] CreateTicketRequest request)
    {
        var ticket = await _ticketService.CreateAsync(GetUserId(), request);
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    [HttpGet]
    public async Task<ActionResult<List<SupportTicketListItemDto>>> GetMyTickets()
    {
        var list = await _ticketService.GetMyTicketsAsync(GetUserId());
        return Ok(list);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<SupportTicketDto>> GetById(long id)
    {
        var ticket = await _ticketService.GetByIdForUserAsync(GetUserId(), id);
        if (ticket != null) return Ok(ticket);
        if (IsAdmin())
        {
            var adminTicket = await _ticketService.GetByIdForAdminAsync(id);
            if (adminTicket != null) return Ok(adminTicket);
        }
        return NotFound();
    }

    [HttpPost("{id:long}/reply")]
    public async Task<ActionResult<SupportTicketDto>> AddReply(long id, [FromBody] AddReplyRequest request)
    {
        var ticket = await _ticketService.AddReplyAsync(GetUserId(), id, request.Body, IsAdmin());
        return Ok(ticket);
    }
}
