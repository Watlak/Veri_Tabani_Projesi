using Otel_Sistemi.DTOs.Konaklama;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class KonaklamaService : IKonaklamaService
{
    private readonly IKonaklamaRepository _repository;

    public KonaklamaService(IKonaklamaRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<BugunGirisCikisViewDto>> GetBugunGirisCikisAsync()
    {
        return _repository.GetBugunGirisCikisFromViewAsync();
    }

    public Task<IEnumerable<KonaklamaListeDto>> GetAllAsync(bool sadeceAktif = false)
    {
        return _repository.GetAllAsync(sadeceAktif);
    }

    public async Task<KonaklamaDetayDto> GetDetailAsync(int konaklamaId, string rol, int? tokenMisafirId)
    {
        var bilgi = await _repository.GetByIdAsync(konaklamaId)
            ?? throw new BusinessException("Konaklama kaydı bulunamadı.", StatusCodes.Status404NotFound);

        if (rol == "misafir" && bilgi.MisafirID != tokenMisafirId)
        {
            throw new BusinessException("Yalnızca kendi konaklama detaylarınızı görüntüleyebilirsiniz.", StatusCodes.Status403Forbidden);
        }

        var tutar = await _repository.HesaplaTutarAsync(konaklamaId);
        var hizmetler = (await _repository.GetHizmetlerAsync(konaklamaId)).ToList();
        var odemeler = (await _repository.GetOdemelerAsync(konaklamaId)).ToList();

        return new KonaklamaDetayDto
        {
            Bilgi = bilgi,
            TutarOzeti = tutar,
            Hizmetler = hizmetler,
            Odemeler = odemeler
        };
    }

    public async Task<KonaklamaTutarDto> HesaplaTutarAsync(int konaklamaId, string rol, int? tokenMisafirId)
    {
        if (rol == "misafir")
        {
            var bilgi = await _repository.GetByIdAsync(konaklamaId)
                ?? throw new BusinessException("Konaklama kaydı bulunamadı.", StatusCodes.Status404NotFound);

            if (bilgi.MisafirID != tokenMisafirId)
            {
                throw new BusinessException("Yalnızca kendi konaklama tutarınızı görüntüleyebilirsiniz.", StatusCodes.Status403Forbidden);
            }
        }

        return await _repository.HesaplaTutarAsync(konaklamaId);
    }

    public async Task<KonaklamaDetayDto> CheckInAsync(CheckInRequestDto dto, int kullaniciId, int? tokenPersonelId)
    {
        var personelId = dto.PersonelID ?? tokenPersonelId
            ?? throw new BusinessException("Check-in işlemi için personel bilgisi bulunamadı.");

        var konaklama = await _repository.CheckInAsync(dto.RezervasyonID, personelId, kullaniciId);
        return await GetDetailAsync(konaklama.KonaklamaID, "resepsiyon", null);
    }

    public async Task<KonaklamaDetayDto> HizmetEkleAsync(int konaklamaId, HizmetEkleRequestDto dto, int kullaniciId)
    {
        await _repository.HizmetEkleAsync(konaklamaId, dto.EkHizmetID, dto.Adet, kullaniciId);
        return await GetDetailAsync(konaklamaId, "resepsiyon", null);
    }

    public async Task<KonaklamaTutarDto> CheckOutAsync(
        int konaklamaId,
        CheckOutRequestDto dto,
        int kullaniciId,
        int? tokenPersonelId)
    {
        var personelId = dto.PersonelID ?? tokenPersonelId
            ?? throw new BusinessException("Check-out işlemi için personel bilgisi bulunamadı.");

        // Ödeme yöntemi doğrulaması bilerek doğrudan sp_CheckOut prosedürüne bırakılır;
        // geçersiz değer (örn. "bitcoin") gönderildiğinde MySQL TRANSACTION + ROLLBACK çalışır.
        var odemeYontemi = dto.OdemeYontemi.Trim().ToLowerInvariant();
        return await _repository.CheckOutAsync(konaklamaId, personelId, odemeYontemi, kullaniciId);
    }
}
