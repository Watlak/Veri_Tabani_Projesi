using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class OdaTipiRepository : IOdaTipiRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public OdaTipiRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<OdaTipi>> GetAllAsync()
    {
        const string sql = """
            SELECT OdaTipiID, TipAdi, Kapasite, Aciklama, TabanFiyat
            FROM OdaTipi
            ORDER BY TabanFiyat;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<OdaTipi>(sql);
    }

    public async Task<OdaTipi?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT OdaTipiID, TipAdi, Kapasite, Aciklama, TabanFiyat
            FROM OdaTipi
            WHERE OdaTipiID = @Id;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<OdaTipi>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(OdaTipi odaTipi)
    {
        const string sql = """
            INSERT INTO OdaTipi (TipAdi, Kapasite, Aciklama, TabanFiyat)
            VALUES (@TipAdi, @Kapasite, @Aciklama, @TabanFiyat);
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.ExecuteScalarAsync<int>(sql, odaTipi);
    }

    public async Task<bool> UpdateAsync(OdaTipi odaTipi)
    {
        const string sql = """
            UPDATE OdaTipi
            SET TipAdi = @TipAdi,
                Kapasite = @Kapasite,
                Aciklama = @Aciklama,
                TabanFiyat = @TabanFiyat
            WHERE OdaTipiID = @OdaTipiID;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, odaTipi);
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM OdaTipi WHERE OdaTipiID = @Id;";

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }
}
