namespace Otel_Sistemi.Entities;

public class EkHizmet
{
    public int EkHizmetID { get; set; }
    public string HizmetAdi { get; set; } = string.Empty;
    public string Kategori { get; set; } = string.Empty;
    public decimal BirimFiyat { get; set; }
}
