using System.ComponentModel.DataAnnotations;

namespace NeologicApi.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string Email { get; set; } = string.Empty;
    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    [MaxLength(256)]
    public string? BinanceApiKey { get; set; }
    [MaxLength(256)]
    public string? BinanceApiSecret { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsActive { get; set; } = true;
    public DateTime? SubscriptionEndDate { get; set; }
    public bool BotEnabled { get; set; }
    [MaxLength(20)]
    public string PreferredSymbol { get; set; } = "BTCUSDT";
    [MaxLength(10)]
    public string PreferredTimeframe { get; set; } = "1h";
    public int Leverage { get; set; } = 8;
    [MaxLength(20)]
    public string MarginType { get; set; } = "ISOLATED";
    public double RiskPercent { get; set; } = 20;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public ICollection<Trade> Trades { get; set; } = new List<Trade>();
}
