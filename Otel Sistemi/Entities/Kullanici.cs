namespace Otel_Sistemi.Entities;

public class Kullanici
{
    public int KullaniciID { get; set; }
    public int RolID { get; set; }
    public int? MisafirID { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string SifreHash { get; set; } = string.Empty;
    public bool Aktif { get; set; } = true;
}
