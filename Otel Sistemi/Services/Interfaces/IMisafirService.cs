using Otel_Sistemi.DTOs.Misafir;
using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Services.Interfaces;

public interface IMisafirService
{
    Task<IEnumerable<Misafir>> GetAllAsync(string? arama = null);
    Task<Misafir> GetByIdAsync(int id);
    Task<Misafir> CreateAsync(MisafirCreateUpdateDto dto);
    Task<Misafir> UpdateAsync(int id, MisafirCreateUpdateDto dto);
    Task DeleteAsync(int id);
}
