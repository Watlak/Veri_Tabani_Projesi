using Otel_Sistemi.DTOs.Temizlik;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class TemizlikKaydiService : ITemizlikKaydiService
{
    private static readonly HashSet<string> GecerliDurumlar = new(StringComparer.OrdinalIgnoreCase)
    {
        "bekliyor", "devam_ediyor", "tamamlandi"
    };

    private readonly ITemizlikKaydiRepository _repository;

    public TemizlikKaydiService(ITemizlikKaydiRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<TemizlikKaydiDetayDto>> GetAllAsync(int? odaId = null, string? durum = null)
    {
        string? normalized = null;
        if (!string.IsNullOrWhiteSpace(durum))
        {
            normalized = ValidateDurum(durum);
        }

        return _repository.GetAllAsync(odaId, normalized);
    }

    public async Task<TemizlikKaydiDetayDto> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id)
            ?? throw new BusinessException("Temizlik kaydı bulunamadı.", StatusCodes.Status404NotFound);
    }

    public async Task<TemizlikKaydiDetayDto> CreateAsync(TemizlikKaydiCreateDto dto)
    {
        var durum = ValidateDurum(dto.Durum);

        var entity = new TemizlikKaydi
        {
            OdaID = dto.OdaID,
            PersonelID = dto.PersonelID,
            Durum = durum
        };

        // Durum 'tamamlandi' ise DB trigger'ı (trg_temizlik_ekle) temizlikteki odayı otomatik 'bos' yapar.
        var id = await _repository.CreateAsync(entity);
        return await GetByIdAsync(id);
    }

    public async Task<TemizlikKaydiDetayDto> UpdateDurumAsync(int id, string durum)
    {
        var normalized = ValidateDurum(durum);

        // Durum 'tamamlandi' yapıldığında DB trigger'ı (trg_temizlik_guncelle) odayı otomatik 'bos' yapar.
        var updated = await _repository.UpdateDurumAsync(id, normalized);
        if (!updated)
        {
            throw new BusinessException("Güncellenecek temizlik kaydı bulunamadı.", StatusCodes.Status404NotFound);
        }

        return await GetByIdAsync(id);
    }

    private static string ValidateDurum(string durum)
    {
        var normalized = durum.Trim().ToLowerInvariant();
        if (!GecerliDurumlar.Contains(normalized))
        {
            throw new BusinessException("Geçersiz temizlik durumu. Geçerli değerler: bekliyor, devam_ediyor, tamamlandi.");
        }

        return normalized;
    }
}
