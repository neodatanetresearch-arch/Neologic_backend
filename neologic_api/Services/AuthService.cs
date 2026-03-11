using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NeologicApi.Data;
using NeologicApi.Models;
using NeologicApi.Models.DTOs;

namespace NeologicApi.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.Email == request.Email))
            return new AuthResponse { Success = false, Message = "Email already registered" };
        if (await _db.Users.AnyAsync(u => u.Phone == request.Phone))
            return new AuthResponse { Success = false, Message = "Phone number already registered" };

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = GenerateJwtToken(user);
        return new AuthResponse { Success = true, Message = "Registration successful", Token = token, Role = user.Role.ToString(), User = MapToProfile(user) };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return new AuthResponse { Success = false, Message = "Invalid credentials" };
        if (!user.IsActive)
            return new AuthResponse { Success = false, Message = "Account is deactivated" };

        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        var token = GenerateJwtToken(user);
        return new AuthResponse { Success = true, Message = "Login successful", Token = token, Role = user.Role.ToString(), User = MapToProfile(user) };
    }

    public async Task<UserProfile?> GetProfileAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        return user == null ? null : MapToProfile(user);
    }

    public async Task<AuthResponse> UpdateSettingsAsync(int userId, UpdateSettingsRequest request)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return new AuthResponse { Success = false, Message = "User not found" };
        if (request.PreferredSymbol != null) user.PreferredSymbol = request.PreferredSymbol;
        if (request.PreferredTimeframe != null) user.PreferredTimeframe = request.PreferredTimeframe;
        if (request.Leverage.HasValue) user.Leverage = request.Leverage.Value;
        if (request.MarginType != null) user.MarginType = request.MarginType;
        if (request.RiskPercent.HasValue) user.RiskPercent = request.RiskPercent.Value;
        await _db.SaveChangesAsync();
        return new AuthResponse { Success = true, Message = "Settings updated", User = MapToProfile(user) };
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"] ?? throw new InvalidOperationException("JWT secret not configured")));
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim("phone", user.Phone)
        };
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UserProfile MapToProfile(User user) => new()
    {
        Id = user.Id, FullName = user.FullName, Email = user.Email, Phone = user.Phone,
        Role = user.Role.ToString(),
        BotEnabled = user.BotEnabled, PreferredSymbol = user.PreferredSymbol, PreferredTimeframe = user.PreferredTimeframe,
        Leverage = user.Leverage, MarginType = user.MarginType, RiskPercent = user.RiskPercent, CreatedAt = user.CreatedAt
    };
}
