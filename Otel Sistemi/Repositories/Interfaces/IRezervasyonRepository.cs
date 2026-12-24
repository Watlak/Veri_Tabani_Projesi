using Otel_Sistemi.DTOs.Rezervasyon;
using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface IRezervasyonRepository
{
    Task<IEnumerable<BosOdaDto>> GetBosOdalarAsync(DateTime girisTarihi, DateTime cikisTarihi, int? odaTipiId = null);
    Task<IEnumerable<RezervasyonDetayDto>> GetAllAsync(string? durum = null, int? misafirId = null, int? odaId = null, DateTime? baslangic = null, DateTime? bitis = null);
    Task<RezervasyonDetayDto?> GetByIdAsync(int id);
    Task<IEnumerable<GecmisKonaklamaDto>> GetGecmisKonaklamalarByMisafirIdAsync(int misafirId);
    Task<Rezervasyon> OlusturAsync(int misafirId, int odaId, int kullaniciId, DateTime girisTarihi, DateTime cikisTarihi, int kisiSayisi);
    Task OnaylaAsync(int rezervasyonId, int kullaniciId);
    Task IptalEtAsync(int rezervasyonId, int kullaniciId);
}
