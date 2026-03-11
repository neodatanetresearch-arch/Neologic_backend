using System.ComponentModel.DataAnnotations;

namespace NeologicApi.Models.DTOs;

public class StartBotRequest
{
    [Required, MaxLength(20)] public string Symbol { get; set; } = "BTCUSDT";
    [Required, MaxLength(10)] public string Timeframe { get; set; } = "1h";
    [Range(1, 125)] public int? Leverage { get; set; }
    public string? MarginType { get; set; }
    [Range(0.1, 100)] public double? RiskPercent { get; set; }
    [Required] public string BinanceApiKey { get; set; } = string.Empty;
    [Required] public string BinanceApiSecret { get; set; } = string.Empty;
}

public class PlaceOrderRequest
{
    [Required, MaxLength(20)] public string Symbol { get; set; } = string.Empty;
    [Required, RegularExpression("^(BUY|SELL)$")] public string Side { get; set; } = string.Empty;
    [Range(0.0001, double.MaxValue)] public double? Quantity { get; set; }
    public double? StopLoss { get; set; }
    public double? TakeProfit { get; set; }
}

public class ClosePositionRequest
{
    [Required, MaxLength(20)] public string Symbol { get; set; } = string.Empty;
}

public class BotStatusResponse
{
    public bool IsRunning { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string Timeframe { get; set; } = string.Empty;
    public DateTime? StartedAt { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class TradeResponse
{
    public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string Side { get; set; } = string.Empty;
    public double EntryPrice { get; set; }
    public double Quantity { get; set; }
    public double StopLoss { get; set; }
    public double TakeProfit { get; set; }
    public double PnlUsd { get; set; }
    public double PnlPct { get; set; }
    public string Status { get; set; } = string.Empty;
    public double? ClosePrice { get; set; }
    public DateTime? CloseTime { get; set; }
    public string? Duration { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PortfolioResponse
{
    public double Balance { get; set; }
    public double Equity { get; set; }
    public double TotalPnl { get; set; }
    public double WinRate { get; set; }
    public int OpenPositions { get; set; }
    public int TotalTrades { get; set; }
    public List<TradeResponse> Positions { get; set; } = new();
}

public class OrderResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public TradeResponse? Trade { get; set; }
}

public class BotCommandResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}

public class SymbolInfo
{
    public string Symbol { get; set; } = string.Empty;
    public double Volume { get; set; }
}

public class MarketDataResponse
{
    public string Symbol { get; set; } = string.Empty;
    public double BidPrice { get; set; }
    public double AskPrice { get; set; }
    public double LastPrice { get; set; }
    public double Volume24h { get; set; }
    public double PriceChange24h { get; set; }
    public double PriceChangePct24h { get; set; }
}
