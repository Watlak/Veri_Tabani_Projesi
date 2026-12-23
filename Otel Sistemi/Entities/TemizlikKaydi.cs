namespace Otel_Sistemi.Entities;

public class TemizlikKaydi
{
    public int TemizlikKaydiID { get; set; }
    public int OdaID { get; set; }
    public int PersonelID { get; set; }
    public DateTime TemizlikTarihi { get; set; }
    public string Durum { get; set; } = "bekliyor";
}
