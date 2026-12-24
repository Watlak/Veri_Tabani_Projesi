using Otel_Sistemi.DTOs.Personel;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class PersonelService : IPersonelService
{
    private static readonly HashSet<string> GecerliGorevler = new(StringComparer.OrdinalIgnoreCase)
    {
        "resepsiyon", "kat_gorevlisi", "yonetici"
    };

    private readonly IPersonelRepository _repository;

    public PersonelService(IPersonelRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<PersonelDetayDto>> GetAllAsync(string? gorev = null)
    {
        string? normalized = null;
        if (!string.IsNullOrWhiteSpace(gorev))
        {
            normalized = ValidateGorev(gorev);
        }

        return _repository.GetAllAsync(normalized);
    }

    public async Task<PersonelDetayDto> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id)
            ?? throw new BusinessException("Personel bulunamadı.", StatusCodes.Status404NotFound);
    }

    public async Task<PersonelDetayDto> CreateAsync(PersonelCreateDto dto)
    {
        var gorev = ValidateGorev(dto.Gorev);

        var hasAnyAccountField = !string.IsNullOrWhiteSpace(dto.KullaniciAdi)
                                 || !string.IsNullOrWhiteSpace(dto.Eposta)
                                 || !string.IsNullOrWhiteSpace(dto.Sifre);

        string? sifreHash = null;
        if (hasAnyAccountField)
        {
            if (gorev == "kat_gorevlisi")
            {
                throw new BusinessException("Kat görevlisi için sistem giriş hesabı tanımlanamaz; yalnızca resepsiyon veya yönetici için hesap açılabilir.");
            }

            if (string.IsNullOrWhiteSpace(dto.KullaniciAdi)
                || string.IsNullOrWhiteSpace(dto.Eposta)
                || string.IsNullOrWhiteSpace(dto.Sifre))
            {
                throw new BusinessException("Personel için giriş hesabı açarken KullaniciAdi, Eposta ve Sifre alanlarının tümü doldurulmalıdır.");
            }

            sifreHash = BCrypt.Net.BCrypt.HashPassword(dto.Sifre);
        }

        var entity = new Personel
        {
            TCKimlikNo = dto.TCKimlikNo.Trim(),
            Ad = dto.Ad.Trim(),
            Soyad = dto.Soyad.Trim(),
            Departman = dto.Departman.Trim(),
            Gorev = gorev,
            IseGirisTarihi = dto.IseGirisTarihi.Date,
            Maas = dto.Maas
        };

        var id = await _repository.CreateAsync(entity, dto.KullaniciAdi, dto.Eposta, sifreHash);
        return await GetByIdAsync(id);
    }

    public async Task<PersonelDetayDto> UpdateAsync(int id, PersonelUpdateDto dto)
    {
        var gorev = ValidateGorev(dto.Gorev);

        var entity = new Personel
        {
            PersonelID = id,
            TCKimlikNo = dto.TCKimlikNo.Trim(),
            Ad = dto.Ad.Trim(),
            Soyad = dto.Soyad.Trim(),
            Departman = dto.Departman.Trim(),
            Gorev = gorev,
            IseGirisTarihi = dto.IseGirisTarihi.Date,
            Maas = dto.Maas
        };

        var updated = await _repository.UpdateAsync(entity);
        if (!updated)
        {
            throw new BusinessException("Güncellenecek personel bulunamadı.", StatusCodes.Status404NotFound);
        }

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            throw new BusinessException("Silinecek personel bulunamadı.", StatusCodes.Status404NotFound);
        }
    }

    private static string ValidateGorev(string gorev)
    {
        var normalized = gorev.Trim().ToLowerInvariant();
        if (!GecerliGorevler.Contains(normalized))
        {
            throw new BusinessException("Geçersiz görev. Geçerli değerler: resepsiyon, kat_gorevlisi, yonetici.");
        }

        return normalized;
    }
}
