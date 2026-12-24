using Otel_Sistemi.DTOs.Konaklama;
using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface IKonaklamaRepository
{
    Task<IEnumerable<BugunGirisCikisViewDto>> GetBugunGirisCikisFromViewAsync();
    Task<IEnumerable<KonaklamaListeDto>> GetAllAsync(bool sadeceAktif = false);
    Task<KonaklamaListeDto?> GetByIdAsync(int konaklamaId);
    Task<IEnumerable<KonaklamaHizmetiDetayDto>> GetHizmetlerAsync(int konaklamaId);
    Task<IEnumerable<OdemeDetayDto>> GetOdemelerAsync(int konaklamaId);
    Task<KonaklamaTutarDto> HesaplaTutarAsync(int konaklamaId);
    Task<Konaklama> CheckInAsync(int rezervasyonId, int personelId, int kullaniciId);
    Task HizmetEkleAsync(int konaklamaId, int ekHizmetId, int adet, int kullaniciId);
    Task<KonaklamaTutarDto> CheckOutAsync(int konaklamaId, int personelId, string odemeYontemi, int kullaniciId);
}
