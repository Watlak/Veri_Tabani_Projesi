namespace Otel_Sistemi.Entities;

public class Odeme
{
    public int OdemeID { get; set; }
    public int KonaklamaID { get; set; }
    public int? AlanKullaniciID { get; set; }
    public decimal Tutar { get; set; }
    public string OdemeYontemi { get; set; } = string.Empty;
    public DateTime OdemeTarihi { get; set; }
}
