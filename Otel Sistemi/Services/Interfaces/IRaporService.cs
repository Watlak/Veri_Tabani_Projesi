using Otel_Sistemi.DTOs.Rapor;

namespace Otel_Sistemi.Services.Interfaces;

public interface IRaporService
{
    Task<AylikRaporSonucDto> GetAylikDolulukGelirAsync(int yil, int ay);
    Task<GrafikTrendRaporuDto> GetAylikTrendAsync(int aySayisi = 6, int? bitisYil = null, int? bitisAy = null);
    Task<DashboardOzetDto> GetDashboardOzetAsync();
    Task<IEnumerable<IslemLogDetayDto>> GetIslemLoglariAsync(string? tabloAdi = null, string? islemTipi = null, int limit = 50);
}
