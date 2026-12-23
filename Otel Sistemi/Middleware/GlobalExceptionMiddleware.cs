using System.Text.Json;
using MySqlConnector;
using Otel_Sistemi.Exceptions;

namespace Otel_Sistemi.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex) when (context.Request.Path.StartsWithSegments("/api"))
        {
            await HandleApiExceptionAsync(context, ex);
        }
    }

    private async Task HandleApiExceptionAsync(HttpContext context, Exception ex)
    {
        int statusCode;
        string message;

        switch (ex)
        {
            case BusinessException businessEx:
                statusCode = businessEx.StatusCode;
                message = businessEx.Message;
                break;

            case UnauthorizedAccessException unauthEx:
                statusCode = StatusCodes.Status401Unauthorized;
                message = unauthEx.Message;
                break;

            case MySqlException mysqlEx:
                (statusCode, message) = MapMySqlException(mysqlEx);
                _logger.LogWarning(mysqlEx, "MySQL hatası ({ErrorCode} / {SqlState}): {Message}",
                    mysqlEx.ErrorCode, mysqlEx.SqlState, mysqlEx.Message);
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                message = _environment.IsDevelopment()
                    ? ex.Message
                    : "Beklenmeyen bir sunucu hatası oluştu.";
                _logger.LogError(ex, "İşlenmeyen API hatası: {Message}", ex.Message);
                break;
        }

        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.StatusCode = statusCode;

        var response = new
        {
            basarili = false,
            hata = message,
            durumKodu = statusCode
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }

    private static (int StatusCode, string Message) MapMySqlException(MySqlException ex)
    {
        // Trigger veya Stored Procedure tarafından SIGNAL SQLSTATE '45000' ile fırlatılan iş kuralları
        if (ex.SqlState == "45000")
        {
            var isConflict = ex.Message.Contains("rezerve", StringComparison.OrdinalIgnoreCase)
                             || ex.Message.Contains("cakis", StringComparison.OrdinalIgnoreCase);
            return (isConflict ? StatusCodes.Status409Conflict : StatusCodes.Status400BadRequest, ex.Message);
        }

        return ex.Number switch
        {
            1062 => (StatusCodes.Status409Conflict, "Bu kayıt zaten mevcut (benzersiz alan çakışması)."),
            1451 => (StatusCodes.Status409Conflict, "Bu kayıt başka tablolarda kullanıldığı için silinemez."),
            1452 => (StatusCodes.Status400BadRequest, "İlişkili kayıt bulunamadı (geçersiz referans)."),
            3819 => (StatusCodes.Status400BadRequest, "Girilen değer veritabanı doğrulama kuralına uymuyor."),
            _ => (StatusCodes.Status500InternalServerError, $"Veritabanı hatası: {ex.Message}")
        };
    }
}
