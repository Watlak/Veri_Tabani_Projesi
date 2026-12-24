using Otel_Sistemi.DTOs.Personel;

namespace Otel_Sistemi.Services.Interfaces;

public interface IPersonelService
{
    Task<IEnumerable<PersonelDetayDto>> GetAllAsync(string? gorev = null);
    Task<PersonelDetayDto> GetByIdAsync(int id);
    Task<PersonelDetayDto> CreateAsync(PersonelCreateDto dto);
    Task<PersonelDetayDto> UpdateAsync(int id, PersonelUpdateDto dto);
    Task DeleteAsync(int id);
}
