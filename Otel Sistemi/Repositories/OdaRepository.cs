using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.DTOs.Oda;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class OdaRepository : IOdaRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public OdaRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<OdaDetayDto>> GetAllAsync()
    {
        const string sql = """
            SELECT o.OdaID, o.OdaTipiID, t.TipAdi, t.Kapasite, t.TabanFiyat,
                   o.OdaNo, o.Kat, o.Durum
            FROM Oda o
            JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
            ORDER BY o.OdaNo;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<OdaDetayDto>(sql);
    }

    public async Task<OdaDetayDto?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT o.OdaID, o.OdaTipiID, t.TipAdi, t.Kapasite, t.TabanFiyat,
                   o.OdaNo, o.Kat, o.Durum
            FROM Oda o
            JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
            WHERE o.OdaID = @Id;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<OdaDetayDto>(sql, new { Id = id });
    }

    public async Task<IEnumerable<OdaDurumViewDto>> GetOdaDurumlariFromViewAsync()
    {
        const string sql = """
            SELECT OdaID, OdaNo, Kat, TipAdi, Durum, SonTemizlikTarihi
            FROM vw_OdaDurumu
            ORDER BY OdaNo;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<OdaDurumViewDto>(sql);
    }

    public async Task<int> CreateAsync(Oda oda)
    {
        const string sql = """
            INSERT INTO Oda (OdaTipiID, OdaNo, Kat, Durum)
            VALUES (@OdaTipiID, @OdaNo, @Kat, @Durum);
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.ExecuteScalarAsync<int>(sql, oda);
    }

    public async Task<bool> UpdateAsync(Oda oda)
    {
        const string sql = """
            UPDATE Oda
            SET OdaTipiID = @OdaTipiID,
                OdaNo = @OdaNo,
                Kat = @Kat,
                Durum = @Durum
            WHERE OdaID = @OdaID;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, oda);
        return affected > 0;
    }

    public async Task<bool> UpdateDurumAsync(int id, string durum)
    {
        const string sql = "UPDATE Oda SET Durum = @Durum WHERE OdaID = @Id;";

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, new { Id = id, Durum = durum });
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Oda WHERE OdaID = @Id;";

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }
}
