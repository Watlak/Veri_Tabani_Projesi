using System.Text.Json;
using Microsoft.JSInterop;
using Otel_Sistemi.DTOs.Auth;

namespace Otel_Sistemi.Frontend;

public class AuthStateService
{
    private const string TokenKey = "otel_jwt_token";
    private const string UserKey = "otel_user_info";
    private const string ExpireKey = "otel_jwt_expire";

    private readonly IJSRuntime _jsRuntime;
    private bool _initialized;

    public AuthStateService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public string? Token { get; private set; }
    public UserInfoDto? CurrentUser { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Token) && CurrentUser is not null;
    public string Rol => CurrentUser?.Rol ?? string.Empty;
    public bool IsYonetici => string.Equals(Rol, "yonetici", StringComparison.OrdinalIgnoreCase);
    public bool IsResepsiyon => string.Equals(Rol, "resepsiyon", StringComparison.OrdinalIgnoreCase);
    public bool IsMisafir => string.Equals(Rol, "misafir", StringComparison.OrdinalIgnoreCase);
    public bool IsPersonel => IsYonetici || IsResepsiyon;

    public event Action? OnChange;

    public async Task EnsureInitializedAsync()
    {
        if (_initialized) return;
        _initialized = true;

        try
        {
            var token = await _jsRuntime.InvokeAsync<string?>("otelStorage.get", TokenKey);
            var userJson = await _jsRuntime.InvokeAsync<string?>("otelStorage.get", UserKey);
            var expireStr = await _jsRuntime.InvokeAsync<string?>("otelStorage.get", ExpireKey);

            if (!string.IsNullOrWhiteSpace(token) && !string.IsNullOrWhiteSpace(userJson))
            {
                if (DateTime.TryParse(expireStr, out var expireUtc) && expireUtc.ToUniversalTime() <= DateTime.UtcNow)
                {
                    await LogoutAsync();
                    return;
                }

                Token = token;
                CurrentUser = JsonSerializer.Deserialize<UserInfoDto>(userJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                NotifyStateChanged();
            }
        }
        catch
        {
            // JS hazır değilse sessizce geç
        }
    }

    public async Task SetAuthAsync(AuthResponseDto auth)
    {
        Token = auth.Token;
        CurrentUser = auth.Kullanici;
        _initialized = true;

        try
        {
            await _jsRuntime.InvokeVoidAsync("otelStorage.set", TokenKey, auth.Token);
            await _jsRuntime.InvokeVoidAsync("otelStorage.set", UserKey, JsonSerializer.Serialize(auth.Kullanici));
            await _jsRuntime.InvokeVoidAsync("otelStorage.set", ExpireKey, auth.BitisZamani.ToString("O"));
        }
        catch
        {
            // ignore
        }

        NotifyStateChanged();
    }

    public async Task LogoutAsync()
    {
        Token = null;
        CurrentUser = null;

        try
        {
            await _jsRuntime.InvokeVoidAsync("otelStorage.remove", TokenKey);
            await _jsRuntime.InvokeVoidAsync("otelStorage.remove", UserKey);
            await _jsRuntime.InvokeVoidAsync("otelStorage.remove", ExpireKey);
        }
        catch
        {
            // ignore
        }

        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
