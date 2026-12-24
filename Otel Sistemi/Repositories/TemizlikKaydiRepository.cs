using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.DTOs.Temizlik;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class TemizlikKaydiRepository : ITemizlikKaydiRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public TemizlikKaydiRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<TemizlikKaydiDetayDto>> GetAllAsync(int? odaId = null, string? durum = null)
    {
        const string sql = """
            SELECT tk.TemizlikKaydiID, tk.OdaID, o.OdaNo,
                   tk.PersonelID, CONCAT(p.Ad, ' ', p.Soyad) AS PersonelAdSoyad,
                   tk.TemizlikTarihi, tk.Durum
            FROM TemizlikKaydi tk
            JOIN Oda o ON o.OdaID = tk.OdaID
            JOIN Personel p ON p.PersonelID = tk.PersonelID
            WHERE (@OdaID IS NULL OR tk.OdaID = @OdaID)
              AND (@Durum IS NULL OR tk.Durum = @Durum)
            ORDER BY tk.TemizlikTarihi DESC, tk.TemizlikKaydiID DESC;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<TemizlikKaydiDetayDto>(sql, new { OdaID = odaId, Durum = durum });
    }

    public async Task<TemizlikKaydiDetayDto?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT tk.TemizlikKaydiID, tk.OdaID, o.OdaNo,
                   tk.PersonelID, CONCAT(p.Ad, ' ', p.Soyad) AS PersonelAdSoyad,
                   tk.TemizlikTarihi, tk.Durum
            FROM TemizlikKaydi tk
            JOIN Oda o ON o.OdaID = tk.OdaID
            JOIN Personel p ON p.PersonelID = tk.PersonelID
            WHERE tk.TemizlikKaydiID = @Id;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<TemizlikKaydiDetayDto>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(TemizlikKaydi kayit)
    {
        const string sql = """
            INSERT INTO TemizlikKaydi (OdaID, PersonelID, Durum)
            VALUES (@OdaID, @PersonelID, @Durum);
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.ExecuteScalarAsync<int>(sql, kayit);
    }

    public async Task<bool> UpdateDurumAsync(int id, string durum)
    {
        const string sql = """
            UPDATE TemizlikKaydi
            SET Durum = @Durum,
                TemizlikTarihi = CASE WHEN @Durum = 'tamamlandi' THEN NOW() ELSE TemizlikTarihi END
            WHERE TemizlikKaydiID = @Id;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, new { Id = id, Durum = durum });
        return affected > 0;
    }
}
