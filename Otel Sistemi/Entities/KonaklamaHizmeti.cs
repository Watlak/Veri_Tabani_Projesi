namespace Otel_Sistemi.Entities;

public class KonaklamaHizmeti
{
    public int KonaklamaHizmetiID { get; set; }
    public int KonaklamaID { get; set; }
    public int EkHizmetID { get; set; }
    public int Adet { get; set; }
    public decimal UygulananBirimFiyat { get; set; }
    public DateTime Tarih { get; set; }
}
