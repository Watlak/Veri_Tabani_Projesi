using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.DTOs.Auth;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class KullaniciRepository : IKullaniciRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public KullaniciRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<KullaniciAuthRecord?> GetByKullaniciAdiOrEpostaAsync(string giris)
    {
        const string sql = """
            SELECT k.KullaniciID,
                   k.RolID,
                   r.RolAdi,
                   k.MisafirID,
                   p.PersonelID,
                   k.KullaniciAdi,
                   k.Eposta,
                   k.SifreHash,
                   k.Aktif,
                   COALESCE(CONCAT(m.Ad, ' ', m.Soyad), CONCAT(p.Ad, ' ', p.Soyad), k.KullaniciAdi) AS AdSoyad
            FROM Kullanici k
            JOIN Rol r ON r.RolID = k.RolID
            LEFT JOIN Misafir m ON m.MisafirID = k.MisafirID
            LEFT JOIN Personel p ON p.KullaniciID = k.KullaniciID
            WHERE k.KullaniciAdi = @Giris OR k.Eposta = @Giris
            LIMIT 1;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<KullaniciAuthRecord>(sql, new { Giris = giris });
    }

    public async Task<KullaniciAuthRecord?> GetByIdAsync(int kullaniciId)
    {
        const string sql = """
            SELECT k.KullaniciID,
                   k.RolID,
                   r.RolAdi,
                   k.MisafirID,
                   p.PersonelID,
                   k.KullaniciAdi,
                   k.Eposta,
                   k.SifreHash,
                   k.Aktif,
                   COALESCE(CONCAT(m.Ad, ' ', m.Soyad), CONCAT(p.Ad, ' ', p.Soyad), k.KullaniciAdi) AS AdSoyad
            FROM Kullanici k
            JOIN Rol r ON r.RolID = k.RolID
            LEFT JOIN Misafir m ON m.MisafirID = k.MisafirID
            LEFT JOIN Personel p ON p.KullaniciID = k.KullaniciID
            WHERE k.KullaniciID = @KullaniciID
            LIMIT 1;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<KullaniciAuthRecord>(sql, new { KullaniciID = kullaniciId });
    }

    public async Task<bool> ExistsByKullaniciAdiOrEpostaAsync(string kullaniciAdi, string eposta)
    {
        const string sql = """
            SELECT EXISTS(
                SELECT 1 FROM Kullanici
                WHERE KullaniciAdi = @KullaniciAdi OR Eposta = @Eposta
            );
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.ExecuteScalarAsync<bool>(sql, new { KullaniciAdi = kullaniciAdi, Eposta = eposta });
    }

    public async Task<int> RegisterMisafirAsync(Misafir misafir, string kullaniciAdi, string sifreHash)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            const string rolSql = "SELECT RolID FROM Rol WHERE RolAdi = 'misafir' LIMIT 1;";
            var rolId = await connection.ExecuteScalarAsync<int?>(rolSql, transaction: transaction);
            if (!rolId.HasValue)
            {
                throw new BusinessException("Sistemde 'misafir' rolü tanımlı değil.", StatusCodes.Status500InternalServerError);
            }

            const string insertMisafirSql = """
                INSERT INTO Misafir (TCKimlikNo, PasaportNo, Ad, Soyad, Telefon, Eposta, DogumTarihi)
                VALUES (@TCKimlikNo, @PasaportNo, @Ad, @Soyad, @Telefon, @Eposta, @DogumTarihi);
                SELECT LAST_INSERT_ID();
                """;

            var misafirId = await connection.ExecuteScalarAsync<int>(insertMisafirSql, new
            {
                TCKimlikNo = string.IsNullOrWhiteSpace(misafir.TCKimlikNo) ? null : misafir.TCKimlikNo.Trim(),
                PasaportNo = string.IsNullOrWhiteSpace(misafir.PasaportNo) ? null : misafir.PasaportNo.Trim(),
                Ad = misafir.Ad.Trim(),
                Soyad = misafir.Soyad.Trim(),
                Telefon = misafir.Telefon.Trim(),
                Eposta = misafir.Eposta.Trim(),
                DogumTarihi = misafir.DogumTarihi.Date
            }, transaction: transaction);

            const string insertKullaniciSql = """
                INSERT INTO Kullanici (RolID, MisafirID, KullaniciAdi, Eposta, SifreHash, Aktif)
                VALUES (@RolID, @MisafirID, @KullaniciAdi, @Eposta, @SifreHash, TRUE);
                SELECT LAST_INSERT_ID();
                """;

            var kullaniciId = await connection.ExecuteScalarAsync<int>(insertKullaniciSql, new
            {
                RolID = rolId.Value,
                MisafirID = misafirId,
                KullaniciAdi = kullaniciAdi.Trim(),
                Eposta = misafir.Eposta.Trim(),
                SifreHash = sifreHash
            }, transaction: transaction);

            await transaction.CommitAsync();
            return kullaniciId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> CheckDatabaseConnectionAsync()
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var result = await connection.ExecuteScalarAsync<int>("SELECT 1;");
        return result == 1;
    }
}
