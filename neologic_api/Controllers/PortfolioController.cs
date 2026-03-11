using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeologicApi.Models.DTOs;
using NeologicApi.Services;

namespace NeologicApi.Controllers;

[Authorize(Roles = "User,Admin")]
[ApiController]
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly ITradingBotService _tradingService;

    public PortfolioController(ITradingBotService tradingService) => _tradingService = tradingService;

    [HttpGet]
    public async Task<ActionResult<PortfolioResponse>> GetPortfolio() => Ok(await _tradingService.GetPortfolioAsync(GetUserId()));

    [HttpGet("trades")]
    public async Task<ActionResult<List<TradeResponse>>> GetTradeHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(await _tradingService.GetTradeHistoryAsync(GetUserId(), page, pageSize));

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
}
