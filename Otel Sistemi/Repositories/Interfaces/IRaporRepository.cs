using Otel_Sistemi.DTOs.Rapor;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface IRaporRepository
{
    Task<List<AylikDolulukGelirSatirDto>> GetAylikDolulukGelirAsync(int yil, int ay);
    Task<DashboardOzetDto> GetDashboardOzetAsync(int yil, int ay);
    Task<IEnumerable<IslemLogDetayDto>> GetIslemLoglariAsync(string? tabloAdi = null, string? islemTipi = null, int limit = 50);
}
