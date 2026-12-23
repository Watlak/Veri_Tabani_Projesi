namespace Otel_Sistemi.Entities;

public class SezonFiyati
{
    public int SezonFiyatiID { get; set; }
    public int OdaTipiID { get; set; }
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public decimal GecelikFiyat { get; set; }
}
