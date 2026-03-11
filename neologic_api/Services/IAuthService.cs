using NeologicApi.Models.DTOs;

namespace NeologicApi.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<UserProfile?> GetProfileAsync(int userId);
    Task<AuthResponse> UpdateSettingsAsync(int userId, UpdateSettingsRequest request);
}
