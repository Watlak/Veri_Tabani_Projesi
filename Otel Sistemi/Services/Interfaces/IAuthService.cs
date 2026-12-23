using Otel_Sistemi.DTOs.Auth;

namespace Otel_Sistemi.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<UserInfoDto> GetCurrentUserAsync(int kullaniciId);
    Task<bool> CheckDatabaseHealthAsync();
}
