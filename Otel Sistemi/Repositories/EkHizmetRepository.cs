using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class EkHizmetRepository : IEkHizmetRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public EkHizmetRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<EkHizmet>> GetAllAsync()
    {
        const string sql = """
            SELECT EkHizmetID, HizmetAdi, Kategori, BirimFiyat
            FROM EkHizmet
            ORDER BY Kategori, HizmetAdi;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<EkHizmet>(sql);
    }

    public async Task<EkHizmet?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT EkHizmetID, HizmetAdi, Kategori, BirimFiyat
            FROM EkHizmet
            WHERE EkHizmetID = @Id;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<EkHizmet>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(EkHizmet ekHizmet)
    {
        const string sql = """
            INSERT INTO EkHizmet (HizmetAdi, Kategori, BirimFiyat)
            VALUES (@HizmetAdi, @Kategori, @BirimFiyat);
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.ExecuteScalarAsync<int>(sql, ekHizmet);
    }

    public async Task<bool> UpdateAsync(EkHizmet ekHizmet)
    {
        const string sql = """
            UPDATE EkHizmet
            SET HizmetAdi = @HizmetAdi,
                Kategori = @Kategori,
                BirimFiyat = @BirimFiyat
            WHERE EkHizmetID = @EkHizmetID;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, ekHizmet);
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM EkHizmet WHERE EkHizmetID = @Id;";

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }
}
