using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components;

namespace Otel_Sistemi.Frontend;

public class ApiResult<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? ErrorMessage { get; init; }
    public int StatusCode { get; init; }

    public static ApiResult<T> Ok(T? data, int statusCode = 200) =>
        new() { Success = true, Data = data, StatusCode = statusCode };

    public static ApiResult<T> Fail(string message, int statusCode) =>
        new() { Success = false, ErrorMessage = message, StatusCode = statusCode };
}

public class ApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly NavigationManager _navigationManager;
    private readonly AuthStateService _authState;

    public ApiClient(
        IHttpClientFactory httpClientFactory,
        NavigationManager navigationManager,
        AuthStateService authState)
    {
        _httpClientFactory = httpClientFactory;
        _navigationManager = navigationManager;
        _authState = authState;
    }

    public Task<ApiResult<T>> GetAsync<T>(string relativeUrl)
        => SendAsync<T>(HttpMethod.Get, relativeUrl, null);

    public Task<ApiResult<T>> PostAsync<T>(string relativeUrl, object? body = null)
        => SendAsync<T>(HttpMethod.Post, relativeUrl, body);

    public Task<ApiResult<T>> PutAsync<T>(string relativeUrl, object? body = null)
        => SendAsync<T>(HttpMethod.Put, relativeUrl, body);

    public Task<ApiResult<T>> PatchAsync<T>(string relativeUrl, object? body = null)
        => SendAsync<T>(HttpMethod.Patch, relativeUrl, body);

    public Task<ApiResult<bool>> DeleteAsync(string relativeUrl)
        => SendAsync<bool>(HttpMethod.Delete, relativeUrl, null);

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string relativeUrl, object? body)
    {
        await _authState.EnsureInitializedAsync();

        try
        {
            var client = _httpClientFactory.CreateClient("OtelApi");
            var requestUri = new Uri(new Uri(_navigationManager.BaseUri), relativeUrl.TrimStart('/'));

            using var request = new HttpRequestMessage(method, requestUri);
            if (!string.IsNullOrWhiteSpace(_authState.Token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _authState.Token);
            }

            if (body is not null)
            {
                request.Content = JsonContent.Create(body);
            }

            using var response = await client.SendAsync(request);
            var statusCode = (int)response.StatusCode;

            if (response.IsSuccessStatusCode)
            {
                if (typeof(T) == typeof(bool) && response.Content.Headers.ContentLength is null or 0)
                {
                    return ApiResult<T>.Ok((T)(object)true, statusCode);
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    return ApiResult<T>.Ok(typeof(T) == typeof(bool) ? (T)(object)true : default, statusCode);
                }

                var raw = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(raw))
                {
                    return ApiResult<T>.Ok(typeof(T) == typeof(bool) ? (T)(object)true : default, statusCode);
                }

                var data = JsonSerializer.Deserialize<T>(raw, JsonOptions);
                return ApiResult<T>.Ok(data, statusCode);
            }

            var errorBody = await response.Content.ReadAsStringAsync();
            var errorMessage = ExtractErrorMessage(errorBody, statusCode);

            if (statusCode == 401 && !relativeUrl.Contains("auth/login", StringComparison.OrdinalIgnoreCase))
            {
                await _authState.LogoutAsync();
            }

            return ApiResult<T>.Fail(errorMessage, statusCode);
        }
        catch (Exception ex)
        {
            return ApiResult<T>.Fail($"Sunucuya ulaşılamadı: {ex.Message}", 0);
        }
    }

    private static string ExtractErrorMessage(string body, int statusCode)
    {
        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;

                if (root.TryGetProperty("hata", out var hataProp) && hataProp.ValueKind == JsonValueKind.String)
                {
                    return hataProp.GetString()!;
                }

                if (root.TryGetProperty("errors", out var errorsProp) && errorsProp.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();
                    foreach (var prop in errorsProp.EnumerateObject())
                    {
                        if (prop.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var item in prop.Value.EnumerateArray())
                            {
                                if (item.ValueKind == JsonValueKind.String)
                                {
                                    messages.Add(item.GetString()!);
                                }
                            }
                        }
                    }

                    if (messages.Count > 0)
                    {
                        return string.Join(" ", messages);
                    }
                }

                if (root.TryGetProperty("title", out var titleProp) && titleProp.ValueKind == JsonValueKind.String)
                {
                    return titleProp.GetString()!;
                }
            }
            catch
            {
                // JSON değilse fallback mesajına düş
            }
        }

        return statusCode switch
        {
            401 => "Oturumunuz geçersiz veya süresi dolmuş. Lütfen tekrar giriş yapın.",
            403 => "Bu işlem için yetkiniz bulunmuyor.",
            404 => "İstenen kayıt bulunamadı.",
            _ => $"İşlem başarısız oldu (HTTP {statusCode})."
        };
    }
}
