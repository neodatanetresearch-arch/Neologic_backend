using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeologicApi.Models.DTOs;
using NeologicApi.Services;

namespace NeologicApi.Controllers;

[Authorize(Roles = "User,Admin")]
[ApiController]
[Route("api/[controller]")]
public class TradingController : ControllerBase
{
    private readonly ITradingBotService _tradingService;

    public TradingController(ITradingBotService tradingService) => _tradingService = tradingService;

    [HttpPost("bot/start")]
    public async Task<ActionResult<BotStatusResponse>> StartBot([FromBody] StartBotRequest request) => Ok(await _tradingService.StartBotAsync(GetUserId(), request));

    [HttpPost("bot/stop")]
    public async Task<ActionResult<BotStatusResponse>> StopBot() => Ok(await _tradingService.StopBotAsync(GetUserId()));

    [HttpGet("bot/status")]
    public async Task<ActionResult<BotStatusResponse>> GetBotStatus() => Ok(await _tradingService.GetBotStatusAsync(GetUserId()));

    [HttpPost("order")]
    public async Task<ActionResult<OrderResponse>> PlaceOrder([FromBody] PlaceOrderRequest request)
    {
        var result = await _tradingService.PlaceOrderAsync(GetUserId(), request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("close-all")]
    public async Task<ActionResult<BotCommandResponse>> CloseAllPositions([FromBody] ClosePositionRequest? request) =>
        Ok(await _tradingService.CloseAllPositionsAsync(GetUserId(), request?.Symbol));

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
}
