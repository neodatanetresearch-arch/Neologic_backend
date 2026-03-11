using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeologicApi.Models.DTOs;
using NeologicApi.Services;

namespace NeologicApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return result.Success ? Ok(result) : Unauthorized(result);
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult GetCurrentUser()
    {
        var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (id == null) return Unauthorized();

        return Ok(new { id = int.Parse(id), email, role });
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<ActionResult<UserProfile>> GetProfile()
    {
        var profile = await _authService.GetProfileAsync(GetUserId());
        return profile == null ? NotFound(new { message = "User not found" }) : Ok(profile);
    }

    [Authorize]
    [HttpPut("settings")]
    public async Task<ActionResult<AuthResponse>> UpdateSettings([FromBody] UpdateSettingsRequest request)
    {
        var result = await _authService.UpdateSettingsAsync(GetUserId(), request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
}
