using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface IMisafirRepository
{
    Task<IEnumerable<Misafir>> GetAllAsync(string? arama = null);
    Task<Misafir?> GetByIdAsync(int id);
    Task<int> CreateAsync(Misafir misafir);
    Task<bool> UpdateAsync(Misafir misafir);
    Task<bool> DeleteAsync(int id);
}
