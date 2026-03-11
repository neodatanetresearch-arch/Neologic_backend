using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeologicApi.Models.DTOs;
using NeologicApi.Services;

namespace NeologicApi.Controllers;

[Authorize(Roles = "User,Admin")]
[ApiController]
[Route("api/[controller]")]
public class MarketDataController : ControllerBase
{
    private readonly ITradingBotService _tradingService;

    public MarketDataController(ITradingBotService tradingService) => _tradingService = tradingService;

    [HttpGet("symbols")]
    public async Task<ActionResult<List<SymbolInfo>>> GetSymbols() => Ok(await _tradingService.GetAvailableSymbolsAsync());

    [HttpGet("{symbol}")]
    public async Task<ActionResult<List<MarketDataResponse>>> GetMarketData(string symbol) => Ok(await _tradingService.GetMarketDataAsync(symbol));
}
