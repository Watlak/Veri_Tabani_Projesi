using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.DTOs.Rezervasyon;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class RezervasyonRepository : IRezervasyonRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public RezervasyonRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<BosOdaDto>> GetBosOdalarAsync(
        DateTime girisTarihi,
        DateTime cikisTarihi,
        int? odaTipiId = null)
    {
        // Veritabanındaki sp_BosOdalariListele saklı prosedürünü çağırır
        const string sql = "CALL sp_BosOdalariListele(@Giris, @Cikis, @OdaTipiID);";

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<BosOdaDto>(sql, new
        {
            Giris = girisTarihi.Date,
            Cikis = cikisTarihi.Date,
            OdaTipiID = odaTipiId
        });
    }

    public async Task<IEnumerable<RezervasyonDetayDto>> GetAllAsync(
        string? durum = null,
        int? misafirId = null,
        int? odaId = null,
        DateTime? baslangic = null,
        DateTime? bitis = null)
    {
        const string sql = """
            SELECT r.RezervasyonID,
                   r.RezervasyonKodu,
                   r.MisafirID,
                   CONCAT(m.Ad, ' ', m.Soyad) AS MisafirAdSoyad,
                   m.Eposta AS MisafirEposta,
                   m.Telefon AS MisafirTelefon,
                   r.OdaID,
                   o.OdaNo,
                   o.OdaTipiID,
                   t.TipAdi,
                   r.KullaniciID,
                   r.GirisTarihi,
                   r.CikisTarihi,
                   r.KisiSayisi,
                   r.Durum,
                   r.OlusturmaTarihi,
                   fn_OdaUcreti(o.OdaTipiID, r.GirisTarihi, r.CikisTarihi) AS TahminiOdaUcreti,
                   k.KonaklamaID,
                   k.CheckInZamani,
                   k.CheckOutZamani
            FROM Rezervasyon r
            JOIN Misafir m ON m.MisafirID = r.MisafirID
            JOIN Oda o ON o.OdaID = r.OdaID
            JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
            LEFT JOIN Konaklama k ON k.RezervasyonID = r.RezervasyonID
            WHERE (@Durum IS NULL OR r.Durum = @Durum)
              AND (@MisafirID IS NULL OR r.MisafirID = @MisafirID)
              AND (@OdaID IS NULL OR r.OdaID = @OdaID)
              AND (@Baslangic IS NULL OR r.CikisTarihi >= @Baslangic)
              AND (@Bitis IS NULL OR r.GirisTarihi <= @Bitis)
            ORDER BY r.OlusturmaTarihi DESC, r.RezervasyonID DESC;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<RezervasyonDetayDto>(sql, new
        {
            Durum = durum,
            MisafirID = misafirId,
            OdaID = odaId,
            Baslangic = baslangic?.Date,
            Bitis = bitis?.Date
        });
    }

    public async Task<RezervasyonDetayDto?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT r.RezervasyonID,
                   r.RezervasyonKodu,
                   r.MisafirID,
                   CONCAT(m.Ad, ' ', m.Soyad) AS MisafirAdSoyad,
                   m.Eposta AS MisafirEposta,
                   m.Telefon AS MisafirTelefon,
                   r.OdaID,
                   o.OdaNo,
                   o.OdaTipiID,
                   t.TipAdi,
                   r.KullaniciID,
                   r.GirisTarihi,
                   r.CikisTarihi,
                   r.KisiSayisi,
                   r.Durum,
                   r.OlusturmaTarihi,
                   fn_OdaUcreti(o.OdaTipiID, r.GirisTarihi, r.CikisTarihi) AS TahminiOdaUcreti,
                   k.KonaklamaID,
                   k.CheckInZamani,
                   k.CheckOutZamani
            FROM Rezervasyon r
            JOIN Misafir m ON m.MisafirID = r.MisafirID
            JOIN Oda o ON o.OdaID = r.OdaID
            JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
            LEFT JOIN Konaklama k ON k.RezervasyonID = r.RezervasyonID
            WHERE r.RezervasyonID = @Id;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<RezervasyonDetayDto>(sql, new { Id = id });
    }

    public async Task<IEnumerable<GecmisKonaklamaDto>> GetGecmisKonaklamalarByMisafirIdAsync(int misafirId)
    {
        const string sql = """
            SELECT k.KonaklamaID,
                   r.RezervasyonID,
                   r.RezervasyonKodu,
                   o.OdaNo,
                   t.TipAdi,
                   r.GirisTarihi,
                   r.CikisTarihi,
                   k.CheckInZamani,
                   k.CheckOutZamani,
                   COALESCE((SELECT SUM(p.Tutar) FROM Odeme p WHERE p.KonaklamaID = k.KonaklamaID), 0) AS ToplamOdenen,
                   COALESCE((SELECT SUM(kh.Adet * kh.UygulananBirimFiyat) FROM KonaklamaHizmeti kh WHERE kh.KonaklamaID = k.KonaklamaID), 0) AS ToplamHizmet,
                   r.Durum AS RezervasyonDurumu
            FROM Konaklama k
            JOIN Rezervasyon r ON r.RezervasyonID = k.RezervasyonID
            JOIN Oda o ON o.OdaID = r.OdaID
            JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
            WHERE r.MisafirID = @MisafirID
            ORDER BY k.CheckInZamani DESC;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<GecmisKonaklamaDto>(sql, new { MisafirID = misafirId });
    }

    public async Task<Rezervasyon> OlusturAsync(
        int misafirId,
        int odaId,
        int kullaniciId,
        DateTime girisTarihi,
        DateTime cikisTarihi,
        int kisiSayisi)
    {
        // sp_RezervasyonOlustur: tarih/çakışma/kapasite trigger'ları ve IslemLog tetiklenir
        const string sql = "CALL sp_RezervasyonOlustur(@MisafirID, @OdaID, @KullaniciID, @Giris, @Cikis, @KisiSayisi);";

        await using var connection = await _connectionFactory.CreateConnectionAsync(kullaniciId);
        return await connection.QuerySingleAsync<Rezervasyon>(sql, new
        {
            MisafirID = misafirId,
            OdaID = odaId,
            KullaniciID = kullaniciId,
            Giris = girisTarihi.Date,
            Cikis = cikisTarihi.Date,
            KisiSayisi = kisiSayisi
        });
    }

    public async Task OnaylaAsync(int rezervasyonId, int kullaniciId)
    {
        const string sql = "CALL sp_RezervasyonOnayla(@RezervasyonID, @KullaniciID);";

        await using var connection = await _connectionFactory.CreateConnectionAsync(kullaniciId);
        await connection.ExecuteAsync(sql, new
        {
            RezervasyonID = rezervasyonId,
            KullaniciID = kullaniciId
        });
    }

    public async Task IptalEtAsync(int rezervasyonId, int kullaniciId)
    {
        const string sql = "CALL sp_RezervasyonIptal(@RezervasyonID, @KullaniciID);";

        await using var connection = await _connectionFactory.CreateConnectionAsync(kullaniciId);
        await connection.ExecuteAsync(sql, new
        {
            RezervasyonID = rezervasyonId,
            KullaniciID = kullaniciId
        });
    }
}
