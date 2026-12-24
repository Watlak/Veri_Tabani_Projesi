using Otel_Sistemi.DTOs.SezonFiyati;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class SezonFiyatiService : ISezonFiyatiService
{
    private readonly ISezonFiyatiRepository _repository;

    public SezonFiyatiService(ISezonFiyatiRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<SezonFiyatiDetayDto>> GetAllAsync(int? odaTipiId = null)
        => _repository.GetAllAsync(odaTipiId);

    public async Task<SezonFiyatiDetayDto> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id)
            ?? throw new BusinessException("Sezon fiyatı bulunamadı.", StatusCodes.Status404NotFound);
    }

    public async Task<SezonFiyatiDetayDto> CreateAsync(SezonFiyatiCreateUpdateDto dto)
    {
        if (dto.BitisTarihi.Date < dto.BaslangicTarihi.Date)
        {
            throw new BusinessException("Bitiş tarihi başlangıç tarihinden küçük olamaz.");
        }

        var entity = new SezonFiyati
        {
            OdaTipiID = dto.OdaTipiID,
            BaslangicTarihi = dto.BaslangicTarihi.Date,
            BitisTarihi = dto.BitisTarihi.Date,
            GecelikFiyat = dto.GecelikFiyat
        };

        var id = await _repository.CreateAsync(entity);
        return await GetByIdAsync(id);
    }

    public async Task<SezonFiyatiDetayDto> UpdateAsync(int id, SezonFiyatiCreateUpdateDto dto)
    {
        if (dto.BitisTarihi.Date < dto.BaslangicTarihi.Date)
        {
            throw new BusinessException("Bitiş tarihi başlangıç tarihinden küçük olamaz.");
        }

        var entity = new SezonFiyati
        {
            SezonFiyatiID = id,
            OdaTipiID = dto.OdaTipiID,
            BaslangicTarihi = dto.BaslangicTarihi.Date,
            BitisTarihi = dto.BitisTarihi.Date,
            GecelikFiyat = dto.GecelikFiyat
        };

        var updated = await _repository.UpdateAsync(entity);
        if (!updated)
        {
            throw new BusinessException("Güncellenecek sezon fiyatı bulunamadı.", StatusCodes.Status404NotFound);
        }

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            throw new BusinessException("Silinecek sezon fiyatı bulunamadı.", StatusCodes.Status404NotFound);
        }
    }
}
