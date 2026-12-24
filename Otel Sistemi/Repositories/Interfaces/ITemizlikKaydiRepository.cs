using Otel_Sistemi.DTOs.Temizlik;
using Otel_Sistemi.Entities;

namespace Otel_Sistemi.Repositories.Interfaces;

public interface ITemizlikKaydiRepository
{
    Task<IEnumerable<TemizlikKaydiDetayDto>> GetAllAsync(int? odaId = null, string? durum = null);
    Task<TemizlikKaydiDetayDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(TemizlikKaydi kayit);
    Task<bool> UpdateDurumAsync(int id, string durum);
}
