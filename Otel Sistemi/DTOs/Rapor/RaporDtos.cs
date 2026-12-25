namespace Otel_Sistemi.DTOs.Rapor;

public class AylikDolulukGelirSatirDto
{
    public string OdaTipi { get; set; } = string.Empty;
    public int OdaSayisi { get; set; }
    public int SatilanGece { get; set; }
    public decimal DolulukOrani { get; set; }
    public decimal Gelir { get; set; }
}

public class AylikRaporSonucDto
{
    public int Yil { get; set; }
    public int Ay { get; set; }
    public string DonemEtiketi { get; set; } = string.Empty;
    public List<AylikDolulukGelirSatirDto> OdaTipiDagilimi { get; set; } = [];
    public AylikDolulukGelirSatirDto GenelToplam { get; set; } = new();
}

public class AylikTrendNoktaDto
{
    public int Yil { get; set; }
    public int Ay { get; set; }
    public string DonemEtiketi { get; set; } = string.Empty;
    public int SatilanGece { get; set; }
    public decimal DolulukOrani { get; set; }
    public decimal Gelir { get; set; }
    public List<AylikDolulukGelirSatirDto> OdaTipiDagilimi { get; set; } = [];
}

public class GrafikTrendRaporuDto
{
    public int AySayisi { get; set; }
    public decimal ToplamGelir { get; set; }
    public decimal OrtalamaDolulukOrani { get; set; }
    public int ToplamSatilanGece { get; set; }
    public List<AylikTrendNoktaDto> Aylar { get; set; } = [];
}

public class OdaDurumSayisiDto
{
    public string Durum { get; set; } = string.Empty;
    public int Sayi { get; set; }
}

public class DashboardOzetDto
{
    public int ToplamOda { get; set; }
    public int BosOda { get; set; }
    public int DoluOda { get; set; }
    public int TemizlikteOda { get; set; }
    public int BakimdaOda { get; set; }
    public int AktifKonaklamaSayisi { get; set; }
    public int BekleyenRezervasyonSayisi { get; set; }
    public int ToplamMisafirSayisi { get; set; }
    public int BugunGirisSayisi { get; set; }
    public int BugunCikisSayisi { get; set; }
    public decimal BuAyDolulukOrani { get; set; }
    public decimal BuAyGelir { get; set; }
    public List<OdaDurumSayisiDto> OdaDurumDagilimi { get; set; } = [];
}

public class IslemLogDetayDto
{
    public long LogID { get; set; }
    public int? KullaniciID { get; set; }
    public string? KullaniciAdi { get; set; }
    public string TabloAdi { get; set; } = string.Empty;
    public int KayitID { get; set; }
    public string IslemTipi { get; set; } = string.Empty;
    public string? EskiDeger { get; set; }
    public string? YeniDeger { get; set; }
    public DateTime IslemZamani { get; set; }
}
