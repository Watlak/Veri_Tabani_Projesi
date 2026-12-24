using Otel_Sistemi.DTOs.OdaTipi;
using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Services.Interfaces;

public interface IOdaTipiService
{
    Task<IEnumerable<OdaTipi>> GetAllAsync();
    Task<OdaTipi> GetByIdAsync(int id);
    Task<OdaTipi> CreateAsync(OdaTipiCreateUpdateDto dto);
    Task<OdaTipi> UpdateAsync(int id, OdaTipiCreateUpdateDto dto);
    Task DeleteAsync(int id);
}
