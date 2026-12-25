using Dapper;
using Otel_Sistemi.Data;
using Otel_Sistemi.DTOs.Rapor;
using Otel_Sistemi.Repositories.Interfaces;

namespace Otel_Sistemi.Repositories;

public class RaporRepository : IRaporRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public RaporRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<AylikDolulukGelirSatirDto>> GetAylikDolulukGelirAsync(int yil, int ay)
    {
        // Veritabanındaki sp_AylikDolulukGelirRaporu saklı prosedürünü çağırır
        const string sql = "CALL sp_AylikDolulukGelirRaporu(@Yil, @Ay);";

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        var rawRows = await connection.QueryAsync<AylikRaporRawRow>(sql, new { Yil = yil, Ay = ay });

        return rawRows.Select(r => new AylikDolulukGelirSatirDto
        {
            OdaTipi = r.OdaTipi,
            OdaSayisi = Convert.ToInt32(r.OdaSayisi),
            SatilanGece = Convert.ToInt32(r.SatilanGece),
            DolulukOrani = r.DolulukOrani,
            Gelir = r.Gelir
        }).ToList();
    }

    public async Task<DashboardOzetDto> GetDashboardOzetAsync(int yil, int ay)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync();

        // Oda durum dağılımı (vw_OdaDurumu üzerinden)
        const string odaDurumSql = """
            SELECT Durum, COUNT(*) AS Sayi
            FROM vw_OdaDurumu
            GROUP BY Durum;
            """;
        var odaDurumlari = (await connection.QueryAsync<OdaDurumRawRow>(odaDurumSql))
            .Select(x => new OdaDurumSayisiDto { Durum = x.Durum, Sayi = Convert.ToInt32(x.Sayi) })
            .ToList();

        // Bugünkü giriş / çıkış sayıları (vw_BugunGirisCikis üzerinden)
        const string bugunSql = """
            SELECT
                SUM(CASE WHEN IslemTipi = 'GIRIS' THEN 1 ELSE 0 END) AS BugunGiris,
                SUM(CASE WHEN IslemTipi = 'CIKIS' THEN 1 ELSE 0 END) AS BugunCikis
            FROM vw_BugunGirisCikis;
            """;
        var bugun = await connection.QuerySingleAsync<BugunRawRow>(bugunSql);

        // Genel sayaçlar
        const string sayacSql = """
            SELECT
                (SELECT COUNT(*) FROM Konaklama WHERE CheckOutZamani IS NULL) AS AktifKonaklama,
                (SELECT COUNT(*) FROM Rezervasyon WHERE Durum = 'beklemede') AS BekleyenRez,
                (SELECT COUNT(*) FROM Misafir) AS ToplamMisafir;
            """;
        var sayac = await connection.QuerySingleAsync<SayacRawRow>(sayacSql);

        // Bu ayın doluluk ve geliri (sp_AylikDolulukGelirRaporu üzerinden)
        var aylikSatirlar = await GetAylikDolulukGelirAsync(yil, ay);
        var genelToplam = aylikSatirlar.FirstOrDefault(x =>
            string.Equals(x.OdaTipi, "GENEL TOPLAM", StringComparison.OrdinalIgnoreCase));

        int GetDurumSayisi(string durum) =>
            odaDurumlari.FirstOrDefault(x => string.Equals(x.Durum, durum, StringComparison.OrdinalIgnoreCase))?.Sayi ?? 0;

        var bos = GetDurumSayisi("bos");
        var dolu = GetDurumSayisi("dolu");
        var temizlikte = GetDurumSayisi("temizlikte");
        var bakimda = GetDurumSayisi("bakimda");

        return new DashboardOzetDto
        {
            ToplamOda = bos + dolu + temizlikte + bakimda,
            BosOda = bos,
            DoluOda = dolu,
            TemizlikteOda = temizlikte,
            BakimdaOda = bakimda,
            AktifKonaklamaSayisi = Convert.ToInt32(sayac.AktifKonaklama),
            BekleyenRezervasyonSayisi = Convert.ToInt32(sayac.BekleyenRez),
            ToplamMisafirSayisi = Convert.ToInt32(sayac.ToplamMisafir),
            BugunGirisSayisi = Convert.ToInt32(bugun.BugunGiris ?? 0),
            BugunCikisSayisi = Convert.ToInt32(bugun.BugunCikis ?? 0),
            BuAyDolulukOrani = genelToplam?.DolulukOrani ?? 0,
            BuAyGelir = genelToplam?.Gelir ?? 0,
            OdaDurumDagilimi = odaDurumlari
        };
    }

    public async Task<IEnumerable<IslemLogDetayDto>> GetIslemLoglariAsync(
        string? tabloAdi = null,
        string? islemTipi = null,
        int limit = 50)
    {
        const string sql = """
            SELECT l.LogID,
                   l.KullaniciID,
                   k.KullaniciAdi,
                   l.TabloAdi,
                   l.KayitID,
                   l.IslemTipi,
                   CAST(l.EskiDeger AS CHAR) AS EskiDeger,
                   CAST(l.YeniDeger AS CHAR) AS YeniDeger,
                   l.IslemZamani
            FROM IslemLog l
            LEFT JOIN Kullanici k ON k.KullaniciID = l.KullaniciID
            WHERE (@TabloAdi IS NULL OR l.TabloAdi = @TabloAdi)
              AND (@IslemTipi IS NULL OR l.IslemTipi = @IslemTipi)
            ORDER BY l.LogID DESC
            LIMIT @Limit;
            """;

        await using var connection = await _connectionFactory.CreateConnectionAsync();
        return await connection.QueryAsync<IslemLogDetayDto>(sql, new
        {
            TabloAdi = tabloAdi,
            IslemTipi = islemTipi,
            Limit = limit
        });
    }

    private sealed class AylikRaporRawRow
    {
        public string OdaTipi { get; set; } = string.Empty;
        public long OdaSayisi { get; set; }
        public decimal SatilanGece { get; set; }
        public decimal DolulukOrani { get; set; }
        public decimal Gelir { get; set; }
    }

    private sealed class OdaDurumRawRow
    {
        public string Durum { get; set; } = string.Empty;
        public long Sayi { get; set; }
    }

    private sealed class BugunRawRow
    {
        public decimal? BugunGiris { get; set; }
        public decimal? BugunCikis { get; set; }
    }

    private sealed class SayacRawRow
    {
        public long AktifKonaklama { get; set; }
        public long BekleyenRez { get; set; }
        public long ToplamMisafir { get; set; }
    }
}
