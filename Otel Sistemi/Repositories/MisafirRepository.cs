using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class MisafirRepository : IMisafirRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public MisafirRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Misafir>> GetAllAsync(string? arama = null)
    {
        const string sql = """
            SELECT MisafirID, TCKimlikNo, PasaportNo, Ad, Soyad, Telefon, Eposta, DogumTarihi
            FROM Misafir
            WHERE (@Arama IS NULL
                   OR Ad LIKE @Desen
                   OR Soyad LIKE @Desen
                   OR CONCAT(Ad, ' ', Soyad) LIKE @Desen
                   OR Eposta LIKE @Desen
                   OR TCKimlikNo LIKE @Desen
                   OR PasaportNo LIKE @Desen
                   OR Telefon LIKE @Desen)
            ORDER BY MisafirID DESC;
            """;

        var trimmed = string.IsNullOrWhiteSpace(arama) ? null : arama.Trim();
        var desen = trimmed is null ? null : $"%{trimmed}%";

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<Misafir>(sql, new { Arama = trimmed, Desen = desen });
    }

    public async Task<Misafir?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT MisafirID, TCKimlikNo, PasaportNo, Ad, Soyad, Telefon, Eposta, DogumTarihi
            FROM Misafir
            WHERE MisafirID = @Id;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<Misafir>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Misafir misafir)
    {
        const string sql = """
            INSERT INTO Misafir (TCKimlikNo, PasaportNo, Ad, Soyad, Telefon, Eposta, DogumTarihi)
            VALUES (@TCKimlikNo, @PasaportNo, @Ad, @Soyad, @Telefon, @Eposta, @DogumTarihi);
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.ExecuteScalarAsync<int>(sql, new
        {
            TCKimlikNo = string.IsNullOrWhiteSpace(misafir.TCKimlikNo) ? null : misafir.TCKimlikNo.Trim(),
            PasaportNo = string.IsNullOrWhiteSpace(misafir.PasaportNo) ? null : misafir.PasaportNo.Trim(),
            Ad = misafir.Ad.Trim(),
            Soyad = misafir.Soyad.Trim(),
            Telefon = misafir.Telefon.Trim(),
            Eposta = misafir.Eposta.Trim(),
            DogumTarihi = misafir.DogumTarihi.Date
        });
    }

    public async Task<bool> UpdateAsync(Misafir misafir)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            const string updateMisafirSql = """
                UPDATE Misafir
                SET TCKimlikNo = @TCKimlikNo,
                    PasaportNo = @PasaportNo,
                    Ad = @Ad,
                    Soyad = @Soyad,
                    Telefon = @Telefon,
                    Eposta = @Eposta,
                    DogumTarihi = @DogumTarihi
                WHERE MisafirID = @MisafirID;
                """;

            var affected = await connection.ExecuteAsync(updateMisafirSql, new
            {
                misafir.MisafirID,
                TCKimlikNo = string.IsNullOrWhiteSpace(misafir.TCKimlikNo) ? null : misafir.TCKimlikNo.Trim(),
                PasaportNo = string.IsNullOrWhiteSpace(misafir.PasaportNo) ? null : misafir.PasaportNo.Trim(),
                Ad = misafir.Ad.Trim(),
                Soyad = misafir.Soyad.Trim(),
                Telefon = misafir.Telefon.Trim(),
                Eposta = misafir.Eposta.Trim(),
                DogumTarihi = misafir.DogumTarihi.Date
            }, transaction);

            if (affected == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            // İlişkili kullanıcı hesabı varsa e-posta bilgisini senkronize tut
            const string syncKullaniciSql = """
                UPDATE Kullanici
                SET Eposta = @Eposta
                WHERE MisafirID = @MisafirID;
                """;

            await connection.ExecuteAsync(syncKullaniciSql, new
            {
                misafir.MisafirID,
                Eposta = misafir.Eposta.Trim()
            }, transaction);

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Misafir WHERE MisafirID = @Id;";

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var affected = await connection.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }
}
