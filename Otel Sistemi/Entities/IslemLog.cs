namespace Otel_Sistemi.Entities;

public class IslemLog
{
    public long LogID { get; set; }
    public int? KullaniciID { get; set; }
    public string TabloAdi { get; set; } = string.Empty;
    public int KayitID { get; set; }
    public string IslemTipi { get; set; } = string.Empty;
    public string? EskiDeger { get; set; }
    public string? YeniDeger { get; set; }
    public DateTime IslemZamani { get; set; }
}
