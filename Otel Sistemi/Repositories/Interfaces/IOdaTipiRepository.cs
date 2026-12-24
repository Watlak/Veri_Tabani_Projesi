using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface IOdaTipiRepository
{
    Task<IEnumerable<OdaTipi>> GetAllAsync();
    Task<OdaTipi?> GetByIdAsync(int id);
    Task<int> CreateAsync(OdaTipi odaTipi);
    Task<bool> UpdateAsync(OdaTipi odaTipi);
    Task<bool> DeleteAsync(int id);
}
