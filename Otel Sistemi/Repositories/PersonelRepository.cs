using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.DTOs.Personel;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class PersonelRepository : IPersonelRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PersonelRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<PersonelDetayDto>> GetAllAsync(string? gorev = null)
    {
        const string sql = """
            SELECT p.PersonelID, p.KullaniciID, k.KullaniciAdi, k.Eposta, k.Aktif AS KullaniciAktif,
                   p.TCKimlikNo, p.Ad, p.Soyad, p.Departman, p.Gorev, p.IseGirisTarihi, p.Maas
            FROM Personel p
            LEFT JOIN Kullanici k ON k.KullaniciID = p.KullaniciID
            WHERE (@Gorev IS NULL OR p.Gorev = @Gorev)
            ORDER BY p.PersonelID;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<PersonelDetayDto>(sql, new { Gorev = gorev });
    }

    public async Task<PersonelDetayDto?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT p.PersonelID, p.KullaniciID, k.KullaniciAdi, k.Eposta, k.Aktif AS KullaniciAktif,
                   p.TCKimlikNo, p.Ad, p.Soyad, p.Departman, p.Gorev, p.IseGirisTarihi, p.Maas
            FROM Personel p
            LEFT JOIN Kullanici k ON k.KullaniciID = p.KullaniciID
            WHERE p.PersonelID = @Id;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<PersonelDetayDto>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Personel personel, string? kullaniciAdi, string? eposta, string? sifreHash)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            int? kullaniciId = null;

            if (!string.IsNullOrWhiteSpace(kullaniciAdi))
            {
                var rolAdi = personel.Gorev == "yonetici" ? "yonetici" : "resepsiyon";
                const string rolSql = "SELECT RolID FROM Rol WHERE RolAdi = @RolAdi LIMIT 1;";
                var rolId = await connection.ExecuteScalarAsync<int?>(rolSql, new { RolAdi = rolAdi }, transaction);

                if (!rolId.HasValue)
                {
                    throw new BusinessException($"Sistemde '{rolAdi}' rolü bulunamadı.", StatusCodes.Status500InternalServerError);
                }

                const string insertKullaniciSql = """
                    INSERT INTO Kullanici (RolID, MisafirID, KullaniciAdi, Eposta, SifreHash, Aktif)
                    VALUES (@RolID, NULL, @KullaniciAdi, @Eposta, @SifreHash, TRUE);
                    SELECT LAST_INSERT_ID();
                    """;

                kullaniciId = await connection.ExecuteScalarAsync<int>(insertKullaniciSql, new
                {
                    RolID = rolId.Value,
                    KullaniciAdi = kullaniciAdi.Trim(),
                    Eposta = eposta!.Trim(),
                    SifreHash = sifreHash!
                }, transaction);
            }

            const string insertPersonelSql = """
                INSERT INTO Personel (KullaniciID, TCKimlikNo, Ad, Soyad, Departman, Gorev, IseGirisTarihi, Maas)
                VALUES (@KullaniciID, @TCKimlikNo, @Ad, @Soyad, @Departman, @Gorev, @IseGirisTarihi, @Maas);
                SELECT LAST_INSERT_ID();
                """;

            var personelId = await connection.ExecuteScalarAsync<int>(insertPersonelSql, new
            {
                KullaniciID = kullaniciId,
                personel.TCKimlikNo,
                personel.Ad,
                personel.Soyad,
                personel.Departman,
                personel.Gorev,
                IseGirisTarihi = personel.IseGirisTarihi.Date,
                personel.Maas
            }, transaction);

            await transaction.CommitAsync();
            return personelId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Personel personel)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            const string sql = """
                UPDATE Personel
                SET TCKimlikNo = @TCKimlikNo,
                    Ad = @Ad,
                    Soyad = @Soyad,
                    Departman = @Departman,
                    Gorev = @Gorev,
                    IseGirisTarihi = @IseGirisTarihi,
                    Maas = @Maas
                WHERE PersonelID = @PersonelID;
                """;

            var affected = await connection.ExecuteAsync(sql, new
            {
                personel.PersonelID,
                personel.TCKimlikNo,
                personel.Ad,
                personel.Soyad,
                personel.Departman,
                personel.Gorev,
                IseGirisTarihi = personel.IseGirisTarihi.Date,
                personel.Maas
            }, transaction);

            if (affected == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            // Personelin giriş hesabı varsa görev değişikliğinde (resepsiyon <-> yonetici) rolünü de güncelle
            if (personel.Gorev is "resepsiyon" or "yonetici")
            {
                const string syncRoleSql = """
                    UPDATE Kullanici k
                    JOIN Personel p ON p.KullaniciID = k.KullaniciID
                    JOIN Rol r ON r.RolAdi = @RolAdi
                    SET k.RolID = r.RolID
                    WHERE p.PersonelID = @PersonelID;
                    """;

                await connection.ExecuteAsync(syncRoleSql, new
                {
                    RolAdi = personel.Gorev,
                    personel.PersonelID
                }, transaction);
            }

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
        await using var connection = await _connectionFactory.CreateConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            var kullaniciId = await connection.ExecuteScalarAsync<int?>(
                "SELECT KullaniciID FROM Personel WHERE PersonelID = @Id;",
                new { Id = id },
                transaction);

            var affected = await connection.ExecuteAsync(
                "DELETE FROM Personel WHERE PersonelID = @Id;",
                new { Id = id },
                transaction);

            if (affected == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            if (kullaniciId.HasValue)
            {
                await connection.ExecuteAsync(
                    "UPDATE Kullanici SET Aktif = FALSE WHERE KullaniciID = @KullaniciID;",
                    new { KullaniciID = kullaniciId.Value },
                    transaction);
            }

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
