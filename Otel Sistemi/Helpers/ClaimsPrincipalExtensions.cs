using System.Security.Claims;

namespace Otel_Sistemi.Helpers;

public static class ClaimsPrincipalExtensions
{
    public static int GetKullaniciId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id)
            ? id
            : throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");
    }

    public static int? GetMisafirId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("MisafirID");
        return int.TryParse(value, out var id) ? id : null;
    }

    public static int? GetPersonelId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("PersonelID");
        return int.TryParse(value, out var id) ? id : null;
    }

    public static string GetRol(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    }
}
