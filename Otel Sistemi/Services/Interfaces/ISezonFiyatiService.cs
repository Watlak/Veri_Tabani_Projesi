using Otel_Sistemi.DTOs.SezonFiyati;

namespace Otel_Sistemi.Services.Interfaces;

public interface ISezonFiyatiService
{
    Task<IEnumerable<SezonFiyatiDetayDto>> GetAllAsync(int? odaTipiId = null);
    Task<SezonFiyatiDetayDto> GetByIdAsync(int id);
    Task<SezonFiyatiDetayDto> CreateAsync(SezonFiyatiCreateUpdateDto dto);
    Task<SezonFiyatiDetayDto> UpdateAsync(int id, SezonFiyatiCreateUpdateDto dto);
    Task DeleteAsync(int id);
}
