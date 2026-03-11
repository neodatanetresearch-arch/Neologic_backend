using System.ComponentModel.DataAnnotations;

namespace NeologicApi.Models.DTOs;

public class RegisterRequest
{
    [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = string.Empty;
    [Required, MaxLength(20)] public string Phone { get; set; } = string.Empty;
    [Required, MinLength(6)] public string Password { get; set; } = string.Empty;
    [Required, Compare(nameof(Password))] public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public class AuthResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public string? Role { get; set; }
    public UserProfile? User { get; set; }
}

public class UserProfile
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public bool BotEnabled { get; set; }
    public string PreferredSymbol { get; set; } = string.Empty;
    public string PreferredTimeframe { get; set; } = string.Empty;
    public int Leverage { get; set; }
    public string MarginType { get; set; } = string.Empty;
    public double RiskPercent { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateSettingsRequest
{
    [MaxLength(20)] public string? PreferredSymbol { get; set; }
    [MaxLength(10)] public string? PreferredTimeframe { get; set; }
    [Range(1, 125)] public int? Leverage { get; set; }
    public string? MarginType { get; set; }
    [Range(0.1, 100)] public double? RiskPercent { get; set; }
}
