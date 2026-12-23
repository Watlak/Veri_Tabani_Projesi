using Otel_Sistemi.DTOs.Auth;
using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface IKullaniciRepository
{
    Task<KullaniciAuthRecord?> GetByKullaniciAdiOrEpostaAsync(string giris);
    Task<KullaniciAuthRecord?> GetByIdAsync(int kullaniciId);
    Task<bool> ExistsByKullaniciAdiOrEpostaAsync(string kullaniciAdi, string eposta);
    Task<int> RegisterMisafirAsync(Misafir misafir, string kullaniciAdi, string sifreHash);
    Task<bool> CheckDatabaseConnectionAsync();
}
