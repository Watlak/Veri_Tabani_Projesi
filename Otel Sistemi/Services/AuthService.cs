using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Otel_Sistemi.DTOs.Auth;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class AuthService : IAuthService
{
    private readonly IKullaniciRepository _kullaniciRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IKullaniciRepository kullaniciRepository, IConfiguration configuration)
    {
        _kullaniciRepository = kullaniciRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _kullaniciRepository.GetByKullaniciAdiOrEpostaAsync(request.KullaniciAdiVeyaEposta.Trim());
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Sifre, user.SifreHash))
        {
            throw new BusinessException("Kullanıcı adı/e-posta veya şifre hatalı.", StatusCodes.Status401Unauthorized);
        }

        if (!user.Aktif)
        {
            throw new BusinessException("Bu kullanıcı hesabı pasif durumdadır.", StatusCodes.Status403Forbidden);
        }

        return GenerateAuthResponse(user);
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.TCKimlikNo) && string.IsNullOrWhiteSpace(request.PasaportNo))
        {
            throw new BusinessException("TC Kimlik No veya Pasaport No alanlarından en az biri zorunludur.");
        }

        if (request.DogumTarihi.Date >= DateTime.Today)
        {
            throw new BusinessException("Geçerli bir doğum tarihi giriniz.");
        }

        var exists = await _kullaniciRepository.ExistsByKullaniciAdiOrEpostaAsync(
            request.KullaniciAdi.Trim(),
            request.Eposta.Trim());

        if (exists)
        {
            throw new BusinessException("Bu kullanıcı adı veya e-posta adresi zaten kayıtlı.", StatusCodes.Status409Conflict);
        }

        var misafir = new Misafir
        {
            TCKimlikNo = request.TCKimlikNo,
            PasaportNo = request.PasaportNo,
            Ad = request.Ad,
            Soyad = request.Soyad,
            Telefon = request.Telefon,
            Eposta = request.Eposta,
            DogumTarihi = request.DogumTarihi
        };

        var sifreHash = BCrypt.Net.BCrypt.HashPassword(request.Sifre);
        var kullaniciId = await _kullaniciRepository.RegisterMisafirAsync(misafir, request.KullaniciAdi, sifreHash);

        var createdUser = await _kullaniciRepository.GetByIdAsync(kullaniciId)
            ?? throw new BusinessException("Kullanıcı kaydı oluşturulamadı.", StatusCodes.Status500InternalServerError);

        return GenerateAuthResponse(createdUser);
    }

    public async Task<UserInfoDto> GetCurrentUserAsync(int kullaniciId)
    {
        var user = await _kullaniciRepository.GetByIdAsync(kullaniciId)
            ?? throw new BusinessException("Kullanıcı bulunamadı.", StatusCodes.Status404NotFound);

        return MapToUserInfo(user);
    }

    public Task<bool> CheckDatabaseHealthAsync()
    {
        return _kullaniciRepository.CheckDatabaseConnectionAsync();
    }

    private AuthResponseDto GenerateAuthResponse(KullaniciAuthRecord user)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var key = jwtSection["Key"]
            ?? throw new InvalidOperationException("Jwt:Key ayarı bulunamadı.");
        var issuer = jwtSection["Issuer"] ?? "OtelSistemiAPI";
        var audience = jwtSection["Audience"] ?? "OtelSistemiClient";
        var expireMinutes = int.TryParse(jwtSection["ExpireMinutes"], out var mins) ? mins : 480;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.KullaniciID.ToString()),
            new(ClaimTypes.Name, user.KullaniciAdi),
            new(ClaimTypes.Email, user.Eposta),
            new(ClaimTypes.Role, user.RolAdi)
        };

        if (user.MisafirID.HasValue)
        {
            claims.Add(new Claim("MisafirID", user.MisafirID.Value.ToString()));
        }

        if (user.PersonelID.HasValue)
        {
            claims.Add(new Claim("PersonelID", user.PersonelID.Value.ToString()));
        }

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(expireMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            BitisZamani = expires,
            Kullanici = MapToUserInfo(user)
        };
    }

    private static UserInfoDto MapToUserInfo(KullaniciAuthRecord user) => new()
    {
        KullaniciID = user.KullaniciID,
        KullaniciAdi = user.KullaniciAdi,
        Eposta = user.Eposta,
        Rol = user.RolAdi,
        AdSoyad = user.AdSoyad,
        MisafirID = user.MisafirID,
        PersonelID = user.PersonelID
    };
}
