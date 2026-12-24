using Otel_Sistemi.DTOs.Oda;
using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface IOdaRepository
{
    Task<IEnumerable<OdaDetayDto>> GetAllAsync();
    Task<OdaDetayDto?> GetByIdAsync(int id);
    Task<IEnumerable<OdaDurumViewDto>> GetOdaDurumlariFromViewAsync();
    Task<int> CreateAsync(Oda oda);
    Task<bool> UpdateAsync(Oda oda);
    Task<bool> UpdateDurumAsync(int id, string durum);
    Task<bool> DeleteAsync(int id);
}
