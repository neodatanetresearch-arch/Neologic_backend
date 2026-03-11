using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NeologicApi.Data;
using NeologicApi.Hubs;
using NeologicApi.Models;
using NeologicApi.Models.DTOs;

namespace NeologicApi.Services;

public class TradingBotService : ITradingBotService
{
    private readonly AppDbContext _db;
    private readonly HttpClient _httpClient;
    private readonly IHubContext<TradingHub> _hubContext;
    private readonly ILogger<TradingBotService> _logger;
    private readonly IConfiguration _config;
    private readonly IAdminService _adminService;
    private readonly IGlobalSettingService _globalSetting;
    private string BotBaseUrl => _config["TradingBot:BaseUrl"] ?? "http://localhost:5050";

    public TradingBotService(AppDbContext db, IHttpClientFactory httpClientFactory, IHubContext<TradingHub> hubContext, ILogger<TradingBotService> logger, IConfiguration config, IAdminService adminService, IGlobalSettingService globalSetting)
    {
        _db = db;
        _httpClient = httpClientFactory.CreateClient("TradingBot");
        _hubContext = hubContext;
        _logger = logger;
        _config = config;
        _adminService = adminService;
        _globalSetting = globalSetting;
    }

    public async Task<BotStatusResponse> StartBotAsync(int userId, StartBotRequest request)
    {
        if (!await _adminService.IsAdminAsync(userId) && await _globalSetting.IsTradingPausedAsync())
            return new BotStatusResponse { Message = "Trading is temporarily paused. Please try again later." };
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return new BotStatusResponse { Message = "User not found" };
        var existingSession = await _db.BotSessions.FirstOrDefaultAsync(s => s.UserId == userId && s.IsRunning);
        if (existingSession != null)
            return new BotStatusResponse { IsRunning = true, Symbol = existingSession.Symbol, Timeframe = existingSession.Timeframe, StartedAt = existingSession.StartedAt, Message = "Bot is already running" };

        if (request.Leverage.HasValue) user.Leverage = request.Leverage.Value;
        if (request.MarginType != null) user.MarginType = request.MarginType;
        if (request.RiskPercent.HasValue) user.RiskPercent = request.RiskPercent.Value;
        user.PreferredSymbol = request.Symbol;
        user.PreferredTimeframe = request.Timeframe;
        user.BotEnabled = true;

        try
        {
            var botRequest = new { user_id = userId, symbol = request.Symbol, timeframe = request.Timeframe, leverage = user.Leverage, margin_type = user.MarginType, risk_percent = user.RiskPercent, api_key = request.BinanceApiKey, api_secret = request.BinanceApiSecret };
            var response = await _httpClient.PostAsJsonAsync($"{BotBaseUrl}/api/bot/start", botRequest);
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) { _logger.LogWarning("Bot start failed: {Status} - {Content}", response.StatusCode, content); return new BotStatusResponse { Message = $"Bot failed to start: {content}" }; }

            var session = new BotSession { UserId = userId, Symbol = request.Symbol, Timeframe = request.Timeframe, IsRunning = true, StartedAt = DateTime.UtcNow };
            _db.BotSessions.Add(session);
            await _db.SaveChangesAsync();
            await _hubContext.Clients.User(userId.ToString()).SendAsync("BotStatusChanged", new { isRunning = true, symbol = request.Symbol });
            return new BotStatusResponse { IsRunning = true, Symbol = request.Symbol, Timeframe = request.Timeframe, StartedAt = session.StartedAt, Message = "Bot started successfully" };
        }
        catch (HttpRequestException ex) { _logger.LogError(ex, "Failed to communicate with trading bot"); return new BotStatusResponse { Message = "Trading bot service is unreachable. Ensure the Python bot is running." }; }
    }

    public async Task<BotStatusResponse> StopBotAsync(int userId)
    {
        var session = await _db.BotSessions.FirstOrDefaultAsync(s => s.UserId == userId && s.IsRunning);
        if (session == null) return new BotStatusResponse { Message = "No active bot session found" };
        try
        {
            await _httpClient.PostAsJsonAsync($"{BotBaseUrl}/api/bot/stop", new { user_id = userId });
            session.IsRunning = false;
            session.StoppedAt = DateTime.UtcNow;
            var user = await _db.Users.FindAsync(userId);
            if (user != null) user.BotEnabled = false;
            await _db.SaveChangesAsync();
            await _hubContext.Clients.User(userId.ToString()).SendAsync("BotStatusChanged", new { isRunning = false });
            return new BotStatusResponse { IsRunning = false, Symbol = session.Symbol, Timeframe = session.Timeframe, StartedAt = session.StartedAt, Message = "Bot stopped successfully" };
        }
        catch (HttpRequestException ex) { _logger.LogError(ex, "Stop bot"); session.IsRunning = false; session.StoppedAt = DateTime.UtcNow; await _db.SaveChangesAsync(); return new BotStatusResponse { Message = "Bot session closed locally." }; }
    }

    public async Task<BotStatusResponse> GetBotStatusAsync(int userId)
    {
        var session = await _db.BotSessions.OrderByDescending(s => s.StartedAt).FirstOrDefaultAsync(s => s.UserId == userId);
        if (session == null) return new BotStatusResponse { Message = "No bot sessions found" };
        return new BotStatusResponse { IsRunning = session.IsRunning, Symbol = session.Symbol, Timeframe = session.Timeframe, StartedAt = session.StartedAt, Message = session.IsRunning ? "Bot is running" : "Bot is stopped" };
    }

    public async Task<OrderResponse> PlaceOrderAsync(int userId, PlaceOrderRequest request)
    {
        if (!await _adminService.IsAdminAsync(userId) && await _globalSetting.IsTradingPausedAsync())
            return new OrderResponse { Success = false, Message = "Trading is temporarily paused. Please try again later." };
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return new OrderResponse { Success = false, Message = "User not found" };
        try
        {
            var botRequest = new { user_id = userId, symbol = request.Symbol, side = request.Side, quantity = request.Quantity, stop_loss = request.StopLoss, take_profit = request.TakeProfit, api_key = "", api_secret = "", leverage = user.Leverage, margin_type = user.MarginType, risk_percent = user.RiskPercent };
            var response = await _httpClient.PostAsJsonAsync($"{BotBaseUrl}/api/trade/place", botRequest);
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) return new OrderResponse { Success = false, Message = $"Order failed: {content}" };
            var botResult = JsonSerializer.Deserialize<JsonElement>(content);
            var trade = new Trade
            {
                UserId = userId, Symbol = request.Symbol, Side = request.Side,
                EntryPrice = botResult.TryGetProperty("entry_price", out var ep) ? ep.GetDouble() : 0,
                Quantity = botResult.TryGetProperty("quantity", out var qty) ? qty.GetDouble() : request.Quantity ?? 0,
                StopLoss = botResult.TryGetProperty("stop_loss", out var sl) ? sl.GetDouble() : request.StopLoss ?? 0,
                TakeProfit = botResult.TryGetProperty("take_profit", out var tp) ? tp.GetDouble() : request.TakeProfit ?? 0,
                RiskReward = 3.0, Status = "OPEN",
                BinanceOrderId = botResult.TryGetProperty("order_id", out var oid) ? oid.GetInt64() : null,
                StopLossOrderId = botResult.TryGetProperty("stop_loss_order_id", out var sloid) ? sloid.GetInt64() : null,
                TakeProfitOrderId = botResult.TryGetProperty("take_profit_order_id", out var tpoid) ? tpoid.GetInt64() : null,
                CreatedAt = DateTime.UtcNow
            };
            _db.Trades.Add(trade);
            await _db.SaveChangesAsync();
            var tradeResponse = MapTradeToResponse(trade);
            await _hubContext.Clients.User(userId.ToString()).SendAsync("TradeOpened", tradeResponse);
            return new OrderResponse { Success = true, Message = $"{request.Side} order placed for {request.Symbol}", Trade = tradeResponse };
        }
        catch (HttpRequestException ex) { _logger.LogError(ex, "Place order"); return new OrderResponse { Success = false, Message = "Trading bot service is unreachable" }; }
    }

    public async Task<BotCommandResponse> CloseAllPositionsAsync(int userId, string? symbol = null)
    {
        if (!await _adminService.IsAdminAsync(userId) && await _globalSetting.IsTradingPausedAsync())
            return new BotCommandResponse { Success = false, Message = "Trading is temporarily paused. Please try again later." };
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return new BotCommandResponse { Success = false, Message = "User not found" };
        try
        {
            await _httpClient.PostAsJsonAsync($"{BotBaseUrl}/api/trade/close-all", new { user_id = userId, symbol, api_key = "", api_secret = "" });
            var openTrades = await _db.Trades.Where(t => t.UserId == userId && t.Status == "OPEN").Where(t => symbol == null || t.Symbol == symbol).ToListAsync();
            foreach (var trade in openTrades) { trade.Status = "CLOSED"; trade.CloseTime = DateTime.UtcNow; }
            await _db.SaveChangesAsync();
            await _hubContext.Clients.User(userId.ToString()).SendAsync("PositionsClosed", new { symbol, count = openTrades.Count });
            return new BotCommandResponse { Success = true, Message = $"Closed {openTrades.Count} position(s)", Data = new { closedCount = openTrades.Count } };
        }
        catch (HttpRequestException ex) { _logger.LogError(ex, "Close positions"); return new BotCommandResponse { Success = false, Message = "Trading bot service is unreachable" }; }
    }

    public async Task<PortfolioResponse> GetPortfolioAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return new PortfolioResponse();
        try
        {
            var response = await _httpClient.GetAsync($"{BotBaseUrl}/api/portfolio?user_id={userId}&api_key=&api_secret=");
            double balance = 0, equity = 0, pnl = 0;
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<JsonElement>(content);
                balance = data.TryGetProperty("balance", out var b) ? b.GetDouble() : 0;
                equity = data.TryGetProperty("equity", out var e) ? e.GetDouble() : 0;
                pnl = data.TryGetProperty("pnl", out var p) ? p.GetDouble() : 0;
            }
            var trades = await _db.Trades.Where(t => t.UserId == userId).OrderByDescending(t => t.CreatedAt).ToListAsync();
            var openTrades = trades.Where(t => t.Status == "OPEN").ToList();
            var closedTrades = trades.Where(t => t.Status != "OPEN").ToList();
            var winRate = closedTrades.Count > 0 ? (double)closedTrades.Count(t => t.PnlUsd > 0) / closedTrades.Count * 100 : 0;
            return new PortfolioResponse { Balance = balance, Equity = equity, TotalPnl = pnl, WinRate = winRate, OpenPositions = openTrades.Count, TotalTrades = trades.Count, Positions = openTrades.Select(MapTradeToResponse).ToList() };
        }
        catch (HttpRequestException ex) { _logger.LogError(ex, "Portfolio"); return new PortfolioResponse(); }
    }

    public async Task<List<TradeResponse>> GetTradeHistoryAsync(int userId, int page = 1, int pageSize = 20)
    {
        var trades = await _db.Trades.Where(t => t.UserId == userId).OrderByDescending(t => t.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return trades.Select(MapTradeToResponse).ToList();
    }

    public async Task<List<MarketDataResponse>> GetMarketDataAsync(string symbol)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BotBaseUrl}/api/market/{symbol}");
            if (!response.IsSuccessStatusCode) return new List<MarketDataResponse>();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<MarketDataResponse>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<MarketDataResponse>();
        }
        catch (HttpRequestException ex) { _logger.LogError(ex, "Market data"); return new List<MarketDataResponse>(); }
    }

    public async Task<List<SymbolInfo>> GetAvailableSymbolsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BotBaseUrl}/api/symbols");
            if (!response.IsSuccessStatusCode) return new List<SymbolInfo>();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<SymbolInfo>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<SymbolInfo>();
        }
        catch (HttpRequestException ex) { _logger.LogError(ex, "Symbols"); return new List<SymbolInfo>(); }
    }

    private static TradeResponse MapTradeToResponse(Trade t) => new()
    {
        Id = t.Id, Symbol = t.Symbol, Side = t.Side, EntryPrice = t.EntryPrice, Quantity = t.Quantity, StopLoss = t.StopLoss, TakeProfit = t.TakeProfit,
        PnlUsd = t.PnlUsd, PnlPct = t.PnlPct, Status = t.Status, ClosePrice = t.ClosePrice, CloseTime = t.CloseTime, Duration = t.Duration, CreatedAt = t.CreatedAt
    };
}
