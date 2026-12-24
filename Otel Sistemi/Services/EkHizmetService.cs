using Otel_Sistemi.DTOs.EkHizmet;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class EkHizmetService : IEkHizmetService
{
    private readonly IEkHizmetRepository _repository;

    public EkHizmetService(IEkHizmetRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<EkHizmet>> GetAllAsync() => _repository.GetAllAsync();

    public async Task<EkHizmet> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id)
            ?? throw new BusinessException("Ek hizmet bulunamadı.", StatusCodes.Status404NotFound);
    }

    public async Task<EkHizmet> CreateAsync(EkHizmetCreateUpdateDto dto)
    {
        var entity = new EkHizmet
        {
            HizmetAdi = dto.HizmetAdi.Trim(),
            Kategori = dto.Kategori.Trim(),
            BirimFiyat = dto.BirimFiyat
        };

        var id = await _repository.CreateAsync(entity);
        return await GetByIdAsync(id);
    }

    public async Task<EkHizmet> UpdateAsync(int id, EkHizmetCreateUpdateDto dto)
    {
        var entity = new EkHizmet
        {
            EkHizmetID = id,
            HizmetAdi = dto.HizmetAdi.Trim(),
            Kategori = dto.Kategori.Trim(),
            BirimFiyat = dto.BirimFiyat
        };

        var updated = await _repository.UpdateAsync(entity);
        if (!updated)
        {
            throw new BusinessException("Güncellenecek ek hizmet bulunamadı.", StatusCodes.Status404NotFound);
        }

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            throw new BusinessException("Silinecek ek hizmet bulunamadı.", StatusCodes.Status404NotFound);
        }
    }
}
