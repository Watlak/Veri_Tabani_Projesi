using Otel_Sistemi.DTOs.OdaTipi;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class OdaTipiService : IOdaTipiService
{
    private readonly IOdaTipiRepository _repository;

    public OdaTipiService(IOdaTipiRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<OdaTipi>> GetAllAsync() => _repository.GetAllAsync();

    public async Task<OdaTipi> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id)
            ?? throw new BusinessException("Oda tipi bulunamadı.", StatusCodes.Status404NotFound);
    }

    public async Task<OdaTipi> CreateAsync(OdaTipiCreateUpdateDto dto)
    {
        var entity = new OdaTipi
        {
            TipAdi = dto.TipAdi.Trim(),
            Kapasite = dto.Kapasite,
            Aciklama = string.IsNullOrWhiteSpace(dto.Aciklama) ? null : dto.Aciklama.Trim(),
            TabanFiyat = dto.TabanFiyat
        };

        var id = await _repository.CreateAsync(entity);
        return await GetByIdAsync(id);
    }

    public async Task<OdaTipi> UpdateAsync(int id, OdaTipiCreateUpdateDto dto)
    {
        var entity = new OdaTipi
        {
            OdaTipiID = id,
            TipAdi = dto.TipAdi.Trim(),
            Kapasite = dto.Kapasite,
            Aciklama = string.IsNullOrWhiteSpace(dto.Aciklama) ? null : dto.Aciklama.Trim(),
            TabanFiyat = dto.TabanFiyat
        };

        var updated = await _repository.UpdateAsync(entity);
        if (!updated)
        {
            throw new BusinessException("Güncellenecek oda tipi bulunamadı.", StatusCodes.Status404NotFound);
        }

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            throw new BusinessException("Silinecek oda tipi bulunamadı.", StatusCodes.Status404NotFound);
        }
    }
}
