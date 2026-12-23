using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel_Sistemi.DTOs.Auth;
using Otel_Sistemi.Helpers;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);
        return Ok(result);
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto request)
    {
        var result = await _authService.RegisterAsync(request);
        return CreatedAtAction(nameof(Me), result);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserInfoDto>> Me()
    {
        var kullaniciId = User.GetKullaniciId();
        var result = await _authService.GetCurrentUserAsync(kullaniciId);
        return Ok(result);
    }

    [HttpGet("health")]
    [AllowAnonymous]
    public async Task<IActionResult> Health()
    {
        var dbOk = await _authService.CheckDatabaseHealthAsync();
        return Ok(new
        {
            durum = dbOk ? "OK" : "ERROR",
            veritabani = "otel_db",
            zaman = DateTime.Now
        });
    }
}
