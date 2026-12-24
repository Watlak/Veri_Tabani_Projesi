using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.DTOs.Konaklama;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class KonaklamaRepository : IKonaklamaRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public KonaklamaRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<BugunGirisCikisViewDto>> GetBugunGirisCikisFromViewAsync()
    {
        // Veritabanındaki vw_BugunGirisCikis görünümünü doğrudan sorgular
        const string sql = """
            SELECT IslemTipi, RezervasyonID, RezervasyonKodu, KonaklamaID,
                   Misafir, Telefon, OdaNo, TipAdi,
                   GirisTarihi, CikisTarihi, KisiSayisi, KonaklamaDurumu
            FROM vw_BugunGirisCikis
            ORDER BY IslemTipi, OdaNo;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<BugunGirisCikisViewDto>(sql);
    }

    public async Task<IEnumerable<KonaklamaListeDto>> GetAllAsync(bool sadeceAktif = false)
    {
        const string sql = """
            SELECT k.KonaklamaID,
                   k.RezervasyonID,
                   r.RezervasyonKodu,
                   r.MisafirID,
                   CONCAT(m.Ad, ' ', m.Soyad) AS MisafirAdSoyad,
                   m.Telefon AS MisafirTelefon,
                   r.OdaID,
                   o.OdaNo,
                   t.TipAdi,
                   o.Durum AS OdaDurumu,
                   r.GirisTarihi,
                   r.CikisTarihi,
                   k.CheckInZamani,
                   k.CheckOutZamani,
                   CONCAT(pin.Ad, ' ', pin.Soyad) AS CheckInPersonel,
                   CASE WHEN pout.PersonelID IS NOT NULL THEN CONCAT(pout.Ad, ' ', pout.Soyad) ELSE NULL END AS CheckOutPersonel,
                   r.Durum AS RezervasyonDurumu
            FROM Konaklama k
            JOIN Rezervasyon r ON r.RezervasyonID = k.RezervasyonID
            JOIN Misafir m ON m.MisafirID = r.MisafirID
            JOIN Oda o ON o.OdaID = r.OdaID
            JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
            JOIN Personel pin ON pin.PersonelID = k.CheckInPersonelID
            LEFT JOIN Personel pout ON pout.PersonelID = k.CheckOutPersonelID
            WHERE (@SadeceAktif = FALSE OR k.CheckOutZamani IS NULL)
            ORDER BY k.CheckInZamani DESC, k.KonaklamaID DESC;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<KonaklamaListeDto>(sql, new { SadeceAktif = sadeceAktif });
    }

    public async Task<KonaklamaListeDto?> GetByIdAsync(int konaklamaId)
    {
        const string sql = """
            SELECT k.KonaklamaID,
                   k.RezervasyonID,
                   r.RezervasyonKodu,
                   r.MisafirID,
                   CONCAT(m.Ad, ' ', m.Soyad) AS MisafirAdSoyad,
                   m.Telefon AS MisafirTelefon,
                   r.OdaID,
                   o.OdaNo,
                   t.TipAdi,
                   o.Durum AS OdaDurumu,
                   r.GirisTarihi,
                   r.CikisTarihi,
                   k.CheckInZamani,
                   k.CheckOutZamani,
                   CONCAT(pin.Ad, ' ', pin.Soyad) AS CheckInPersonel,
                   CASE WHEN pout.PersonelID IS NOT NULL THEN CONCAT(pout.Ad, ' ', pout.Soyad) ELSE NULL END AS CheckOutPersonel,
                   r.Durum AS RezervasyonDurumu
            FROM Konaklama k
            JOIN Rezervasyon r ON r.RezervasyonID = k.RezervasyonID
            JOIN Misafir m ON m.MisafirID = r.MisafirID
            JOIN Oda o ON o.OdaID = r.OdaID
            JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
            JOIN Personel pin ON pin.PersonelID = k.CheckInPersonelID
            LEFT JOIN Personel pout ON pout.PersonelID = k.CheckOutPersonelID
            WHERE k.KonaklamaID = @KonaklamaID;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<KonaklamaListeDto>(sql, new { KonaklamaID = konaklamaId });
    }

    public async Task<IEnumerable<KonaklamaHizmetiDetayDto>> GetHizmetlerAsync(int konaklamaId)
    {
        const string sql = """
            SELECT kh.KonaklamaHizmetiID,
                   kh.KonaklamaID,
                   kh.EkHizmetID,
                   eh.HizmetAdi,
                   eh.Kategori,
                   kh.Adet,
                   kh.UygulananBirimFiyat,
                   kh.Tarih
            FROM KonaklamaHizmeti kh
            JOIN EkHizmet eh ON eh.EkHizmetID = kh.EkHizmetID
            WHERE kh.KonaklamaID = @KonaklamaID
            ORDER BY kh.Tarih DESC, kh.KonaklamaHizmetiID DESC;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<KonaklamaHizmetiDetayDto>(sql, new { KonaklamaID = konaklamaId });
    }

    public async Task<IEnumerable<OdemeDetayDto>> GetOdemelerAsync(int konaklamaId)
    {
        const string sql = """
            SELECT o.OdemeID,
                   o.KonaklamaID,
                   o.AlanKullaniciID,
                   k.KullaniciAdi AS AlanKullaniciAdi,
                   o.Tutar,
                   o.OdemeYontemi,
                   o.OdemeTarihi
            FROM Odeme o
            LEFT JOIN Kullanici k ON k.KullaniciID = o.AlanKullaniciID
            WHERE o.KonaklamaID = @KonaklamaID
            ORDER BY o.OdemeTarihi DESC;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<OdemeDetayDto>(sql, new { KonaklamaID = konaklamaId });
    }

    public async Task<KonaklamaTutarDto> HesaplaTutarAsync(int konaklamaId)
    {
        // Veritabanındaki sp_KonaklamaTutariHesapla saklı prosedürünü çağırır
        const string sql = "CALL sp_KonaklamaTutariHesapla(@KonaklamaID);";

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QuerySingleAsync<KonaklamaTutarDto>(sql, new { KonaklamaID = konaklamaId });
    }

    public async Task<Konaklama> CheckInAsync(int rezervasyonId, int personelId, int kullaniciId)
    {
        // sp_CheckIn: Konaklama ekler ve trg_checkin_oda_dolu trigger'ı odayı 'dolu' yapar
        const string sql = "CALL sp_CheckIn(@RezervasyonID, @PersonelID);";

        await using var connection = await _connectionFactory.CreateConnectionAsync(kullaniciId);
        return await connection.QuerySingleAsync<Konaklama>(sql, new
        {
            RezervasyonID = rezervasyonId,
            PersonelID = personelId
        });
    }

    public async Task HizmetEkleAsync(int konaklamaId, int ekHizmetId, int adet, int kullaniciId)
    {
        // sp_HizmetEkle: açık konaklamaya o anki birim fiyatla ek hizmet işler
        const string sql = "CALL sp_HizmetEkle(@KonaklamaID, @EkHizmetID, @Adet);";

        await using var connection = await _connectionFactory.CreateConnectionAsync(kullaniciId);
        await connection.ExecuteAsync(sql, new
        {
            KonaklamaID = konaklamaId,
            EkHizmetID = ekHizmetId,
            Adet = adet
        });
    }

    public async Task<KonaklamaTutarDto> CheckOutAsync(int konaklamaId, int personelId, string odemeYontemi, int kullaniciId)
    {
        // sp_CheckOut: tek TRANSACTION içinde check-out, ödeme ve oda 'temizlikte' işlemi yapar;
        // hata durumunda (örn. geçersiz ödeme türü) tüm değişiklikleri ROLLBACK eder.
        const string sql = "CALL sp_CheckOut(@KonaklamaID, @PersonelID, @OdemeYontemi);";

        await using var connection = await _connectionFactory.CreateConnectionAsync(kullaniciId);
        return await connection.QuerySingleAsync<KonaklamaTutarDto>(sql, new
        {
            KonaklamaID = konaklamaId,
            PersonelID = personelId,
            OdemeYontemi = odemeYontemi
        });
    }
}
