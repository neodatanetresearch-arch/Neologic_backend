using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeologicApi.Services;

namespace NeologicApi.Controllers;

[Authorize(Roles = "User,Admin")]
[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatBotService _chatBot;

    public ChatController(IChatBotService chatBot) => _chatBot = chatBot;

    [HttpGet("history")]
    public async Task<ActionResult> GetHistory([FromQuery] int limit = 50)
    {
        var messages = await _chatBot.GetHistoryAsync(GetUserId(), Math.Clamp(limit, 1, 200));
        return Ok(messages.Select(m => new { m.Id, m.Content, m.IsFromBot, m.CreatedAt }));
    }

    [HttpPost("send")]
    public async Task<ActionResult> SendMessage([FromBody] ChatSendRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message)) return BadRequest(new { message = "Message is required" });
        var botReply = await _chatBot.SendMessageAsync(GetUserId(), request.Message.Trim());
        return Ok(new { botReply.Id, botReply.Content, botReply.IsFromBot, botReply.CreatedAt });
    }

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
}

public class ChatSendRequest
{
    public string Message { get; set; } = string.Empty;
}
