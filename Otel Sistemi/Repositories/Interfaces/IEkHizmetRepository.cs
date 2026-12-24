using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface IEkHizmetRepository
{
    Task<IEnumerable<EkHizmet>> GetAllAsync();
    Task<EkHizmet?> GetByIdAsync(int id);
    Task<int> CreateAsync(EkHizmet ekHizmet);
    Task<bool> UpdateAsync(EkHizmet ekHizmet);
    Task<bool> DeleteAsync(int id);
}
