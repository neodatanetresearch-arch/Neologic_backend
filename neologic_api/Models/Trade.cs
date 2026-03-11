using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NeologicApi.Models;

public class Trade
{
    [Key]
    public int Id { get; set; }
    public int UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
    [Required, MaxLength(20)]
    public string Symbol { get; set; } = string.Empty;
    [Required, MaxLength(10)]
    public string Side { get; set; } = string.Empty;
    public double EntryPrice { get; set; }
    public double Quantity { get; set; }
    public double StopLoss { get; set; }
    public double TakeProfit { get; set; }
    public double RiskReward { get; set; } = 3.0;
    public double PnlUsd { get; set; }
    public double PnlPct { get; set; }
    [Required, MaxLength(20)]
    public string Status { get; set; } = "OPEN";
    public double? ClosePrice { get; set; }
    public DateTime? CloseTime { get; set; }
    public string? Duration { get; set; }
    public long? BinanceOrderId { get; set; }
    public long? StopLossOrderId { get; set; }
    public long? TakeProfitOrderId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
