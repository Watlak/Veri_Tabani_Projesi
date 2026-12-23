namespace Otel_Sistemi.Entities;

public class Personel
{
    public int PersonelID { get; set; }
    public int? KullaniciID { get; set; }
    public string TCKimlikNo { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Departman { get; set; } = string.Empty;
    public string Gorev { get; set; } = string.Empty;
    public DateTime IseGirisTarihi { get; set; }
    public decimal Maas { get; set; }
}
