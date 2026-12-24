using Otel_Sistemi.DTOs.EkHizmet;
using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Services.Interfaces;

public interface IEkHizmetService
{
    Task<IEnumerable<EkHizmet>> GetAllAsync();
    Task<EkHizmet> GetByIdAsync(int id);
    Task<EkHizmet> CreateAsync(EkHizmetCreateUpdateDto dto);
    Task<EkHizmet> UpdateAsync(int id, EkHizmetCreateUpdateDto dto);
    Task DeleteAsync(int id);
}
