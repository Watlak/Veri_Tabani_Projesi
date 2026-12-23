namespace Otel_Sistemi.Entities;

public class Misafir
{
    public int MisafirID { get; set; }
    public string? TCKimlikNo { get; set; }
    public string? PasaportNo { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public DateTime DogumTarihi { get; set; }
}
