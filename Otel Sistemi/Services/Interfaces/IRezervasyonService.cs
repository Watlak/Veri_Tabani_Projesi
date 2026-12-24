using Otel_Sistemi.DTOs.Rezervasyon;

namespace Otel_Sistemi.Services.Interfaces;

public interface IRezervasyonService
{
    Task<IEnumerable<BosOdaDto>> GetBosOdalarAsync(DateTime girisTarihi, DateTime cikisTarihi, int? odaTipiId = null);
    Task<IEnumerable<RezervasyonDetayDto>> GetAllAsync(string? durum = null, int? misafirId = null, int? odaId = null, DateTime? baslangic = null, DateTime? bitis = null);
    Task<RezervasyonDetayDto> GetByIdAsync(int id, string rol, int? misafirId);
    Task<IEnumerable<RezervasyonDetayDto>> GetMyReservationsAsync(int misafirId);
    Task<IEnumerable<GecmisKonaklamaDto>> GetMyPastStaysAsync(int misafirId);
    Task<RezervasyonDetayDto> CreateAsync(RezervasyonCreateDto dto, int kullaniciId, string rol, int? tokenMisafirId);
    Task<RezervasyonOnaySonucDto> ConfirmAsync(int rezervasyonId, int kullaniciId);
    Task<RezervasyonDetayDto> CancelAsync(int rezervasyonId, int kullaniciId, string rol, int? tokenMisafirId);
}
