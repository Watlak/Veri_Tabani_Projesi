using Otel_Sistemi.DTOs.Temizlik;

namespace Otel_Sistemi.Services.Interfaces;

public interface ITemizlikKaydiService
{
    Task<IEnumerable<TemizlikKaydiDetayDto>> GetAllAsync(int? odaId = null, string? durum = null);
    Task<TemizlikKaydiDetayDto> GetByIdAsync(int id);
    Task<TemizlikKaydiDetayDto> CreateAsync(TemizlikKaydiCreateDto dto);
    Task<TemizlikKaydiDetayDto> UpdateDurumAsync(int id, string durum);
}
