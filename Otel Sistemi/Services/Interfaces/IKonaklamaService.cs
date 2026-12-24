using Otel_Sistemi.DTOs.Konaklama;

namespace Otel_Sistemi.Services.Interfaces;

public interface IKonaklamaService
{
    Task<IEnumerable<BugunGirisCikisViewDto>> GetBugunGirisCikisAsync();
    Task<IEnumerable<KonaklamaListeDto>> GetAllAsync(bool sadeceAktif = false);
    Task<KonaklamaDetayDto> GetDetailAsync(int konaklamaId, string rol, int? tokenMisafirId);
    Task<KonaklamaTutarDto> HesaplaTutarAsync(int konaklamaId, string rol, int? tokenMisafirId);
    Task<KonaklamaDetayDto> CheckInAsync(CheckInRequestDto dto, int kullaniciId, int? tokenPersonelId);
    Task<KonaklamaDetayDto> HizmetEkleAsync(int konaklamaId, HizmetEkleRequestDto dto, int kullaniciId);
    Task<KonaklamaTutarDto> CheckOutAsync(int konaklamaId, CheckOutRequestDto dto, int kullaniciId, int? tokenPersonelId);
}
