using Otel_Sistemi.DTOs.Personel;
using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface IPersonelRepository
{
    Task<IEnumerable<PersonelDetayDto>> GetAllAsync(string? gorev = null);
    Task<PersonelDetayDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(Personel personel, string? kullaniciAdi, string? eposta, string? sifreHash);
    Task<bool> UpdateAsync(Personel personel);
    Task<bool> DeleteAsync(int id);
}
