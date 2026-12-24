using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.DTOs.SezonFiyati;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class SezonFiyatiRepository : ISezonFiyatiRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public SezonFiyatiRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<SezonFiyatiDetayDto>> GetAllAsync(int? odaTipiId = null)
    {
        const string sql = """
            SELECT s.SezonFiyatiID, s.OdaTipiID, t.TipAdi,
                   s.BaslangicTarihi, s.BitisTarihi, s.GecelikFiyat
            FROM SezonFiyati s
            JOIN OdaTipi t ON t.OdaTipiID = s.OdaTipiID
            WHERE (@OdaTipiID IS NULL OR s.OdaTipiID = @OdaTipiID)
            ORDER BY s.OdaTipiID, s.BaslangicTarihi;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<SezonFiyatiDetayDto>(sql, new { OdaTipiID = odaTipiId });
    }

    public async Task<SezonFiyatiDetayDto?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT s.SezonFiyatiID, s.OdaTipiID, t.TipAdi,
                   s.BaslangicTarihi, s.BitisTarihi, s.GecelikFiyat
            FROM SezonFiyati s
            JOIN OdaTipi t ON t.OdaTipiID = s.OdaTipiID
            WHERE s.SezonFiyatiID = @Id;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<SezonFiyatiDetayDto>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(SezonFiyati sezonFiyati)
    {
        const string sql = """
            INSERT INTO SezonFiyati (OdaTipiID, BaslangicTarihi, BitisTarihi, GecelikFiyat)
            VALUES (@OdaTipiID, @BaslangicTarihi, @BitisTarihi, @GecelikFiyat);
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.ExecuteScalarAsync<int>(sql, new
        {
            sezonFiyati.OdaTipiID,
            BaslangicTarihi = sezonFiyati.BaslangicTarihi.Date,
            BitisTarihi = sezonFiyati.BitisTarihi.Date,
            sezonFiyati.GecelikFiyat
        });
    }

    public async Task<bool> UpdateAsync(SezonFiyati sezonFiyati)
    {
        const string sql = """
            UPDATE SezonFiyati
            SET OdaTipiID = @OdaTipiID,
                BaslangicTarihi = @BaslangicTarihi,
                BitisTarihi = @BitisTarihi,
                GecelikFiyat = @GecelikFiyat
            WHERE SezonFiyatiID = @SezonFiyatiID;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, new
        {
            sezonFiyati.SezonFiyatiID,
            sezonFiyati.OdaTipiID,
            BaslangicTarihi = sezonFiyati.BaslangicTarihi.Date,
            BitisTarihi = sezonFiyati.BitisTarihi.Date,
            sezonFiyati.GecelikFiyat
        });
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM SezonFiyati WHERE SezonFiyatiID = @Id;";

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }
}
