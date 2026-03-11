using NeologicApi.Models.DTOs;

namespace NeologicApi.Services;

public interface ITradingBotService
{
    Task<BotStatusResponse> StartBotAsync(int userId, StartBotRequest request);
    Task<BotStatusResponse> StopBotAsync(int userId);
    Task<BotStatusResponse> GetBotStatusAsync(int userId);
    Task<OrderResponse> PlaceOrderAsync(int userId, PlaceOrderRequest request);
    Task<BotCommandResponse> CloseAllPositionsAsync(int userId, string? symbol = null);
    Task<PortfolioResponse> GetPortfolioAsync(int userId);
    Task<List<TradeResponse>> GetTradeHistoryAsync(int userId, int page = 1, int pageSize = 20);
    Task<List<MarketDataResponse>> GetMarketDataAsync(string symbol);
    Task<List<SymbolInfo>> GetAvailableSymbolsAsync();
}
