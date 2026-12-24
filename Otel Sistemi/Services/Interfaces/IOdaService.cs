using Otel_Sistemi.DTOs.Oda;

namespace Otel_Sistemi.Services.Interfaces;

public interface IOdaService
{
    Task<IEnumerable<OdaDetayDto>> GetAllAsync();
    Task<OdaDetayDto> GetByIdAsync(int id);
    Task<IEnumerable<OdaDurumViewDto>> GetOdaDurumlariAsync();
    Task<OdaDetayDto> CreateAsync(OdaCreateDto dto);
    Task<OdaDetayDto> UpdateAsync(int id, OdaUpdateDto dto);
    Task<OdaDetayDto> UpdateDurumAsync(int id, string durum);
    Task DeleteAsync(int id);
}
