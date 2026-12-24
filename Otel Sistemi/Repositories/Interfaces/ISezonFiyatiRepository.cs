using Otel_Sistemi.DTOs.SezonFiyati;
using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface ISezonFiyatiRepository
{
    Task<IEnumerable<SezonFiyatiDetayDto>> GetAllAsync(int? odaTipiId = null);
    Task<SezonFiyatiDetayDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(SezonFiyati sezonFiyati);
    Task<bool> UpdateAsync(SezonFiyati sezonFiyati);
    Task<bool> DeleteAsync(int id);
}
