using Otel_Sistemi.DTOs.Misafir;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class MisafirService : IMisafirService
{
    private readonly IMisafirRepository _repository;

    public MisafirService(IMisafirRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Misafir>> GetAllAsync(string? arama = null) => _repository.GetAllAsync(arama);

    public async Task<Misafir> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id)
            ?? throw new BusinessException("Misafir bulunamadı.", StatusCodes.Status404NotFound);
    }

    public async Task<Misafir> CreateAsync(MisafirCreateUpdateDto dto)
    {
        ValidateDto(dto);

        var entity = MapToEntity(0, dto);
        var id = await _repository.CreateAsync(entity);
        return await GetByIdAsync(id);
    }

    public async Task<Misafir> UpdateAsync(int id, MisafirCreateUpdateDto dto)
    {
        ValidateDto(dto);

        var entity = MapToEntity(id, dto);
        var updated = await _repository.UpdateAsync(entity);
        if (!updated)
        {
            throw new BusinessException("Güncellenecek misafir bulunamadı.", StatusCodes.Status404NotFound);
        }

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            throw new BusinessException("Silinecek misafir bulunamadı.", StatusCodes.Status404NotFound);
        }
    }

    private static void ValidateDto(MisafirCreateUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.TCKimlikNo) && string.IsNullOrWhiteSpace(dto.PasaportNo))
        {
            throw new BusinessException("TC Kimlik No veya Pasaport No alanlarından en az biri zorunludur.");
        }

        if (dto.DogumTarihi.Date >= DateTime.Today)
        {
            throw new BusinessException("Geçerli bir doğum tarihi giriniz.");
        }
    }

    private static Misafir MapToEntity(int id, MisafirCreateUpdateDto dto) => new()
    {
        MisafirID = id,
        TCKimlikNo = dto.TCKimlikNo,
        PasaportNo = dto.PasaportNo,
        Ad = dto.Ad,
        Soyad = dto.Soyad,
        Telefon = dto.Telefon,
        Eposta = dto.Eposta,
        DogumTarihi = dto.DogumTarihi.Date
    };
}
