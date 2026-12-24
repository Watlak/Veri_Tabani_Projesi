using Otel_Sistemi.DTOs.Oda;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class OdaService : IOdaService
{
    private static readonly HashSet<string> GecerliDurumlar = new(StringComparer.OrdinalIgnoreCase)
    {
        "bos", "dolu", "temizlikte", "bakimda"
    };

    private readonly IOdaRepository _repository;

    public OdaService(IOdaRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<OdaDetayDto>> GetAllAsync() => _repository.GetAllAsync();

    public async Task<OdaDetayDto> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id)
            ?? throw new BusinessException("Oda bulunamadı.", StatusCodes.Status404NotFound);
    }

    public Task<IEnumerable<OdaDurumViewDto>> GetOdaDurumlariAsync() => _repository.GetOdaDurumlariFromViewAsync();

    public async Task<OdaDetayDto> CreateAsync(OdaCreateDto dto)
    {
        var durum = ValidateDurum(dto.Durum);

        var entity = new Oda
        {
            OdaTipiID = dto.OdaTipiID,
            OdaNo = dto.OdaNo.Trim(),
            Kat = dto.Kat,
            Durum = durum
        };

        var id = await _repository.CreateAsync(entity);
        return await GetByIdAsync(id);
    }

    public async Task<OdaDetayDto> UpdateAsync(int id, OdaUpdateDto dto)
    {
        var durum = ValidateDurum(dto.Durum);

        var entity = new Oda
        {
            OdaID = id,
            OdaTipiID = dto.OdaTipiID,
            OdaNo = dto.OdaNo.Trim(),
            Kat = dto.Kat,
            Durum = durum
        };

        var updated = await _repository.UpdateAsync(entity);
        if (!updated)
        {
            throw new BusinessException("Güncellenecek oda bulunamadı.", StatusCodes.Status404NotFound);
        }

        return await GetByIdAsync(id);
    }

    public async Task<OdaDetayDto> UpdateDurumAsync(int id, string durum)
    {
        var normalized = ValidateDurum(durum);

        var updated = await _repository.UpdateDurumAsync(id, normalized);
        if (!updated)
        {
            throw new BusinessException("Güncellenecek oda bulunamadı.", StatusCodes.Status404NotFound);
        }

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            throw new BusinessException("Silinecek oda bulunamadı.", StatusCodes.Status404NotFound);
        }
    }

    private static string ValidateDurum(string durum)
    {
        var normalized = durum.Trim().ToLowerInvariant();
        if (!GecerliDurumlar.Contains(normalized))
        {
            throw new BusinessException("Geçersiz oda durumu. Geçerli değerler: bos, dolu, temizlikte, bakimda.");
        }

        return normalized;
    }
}
