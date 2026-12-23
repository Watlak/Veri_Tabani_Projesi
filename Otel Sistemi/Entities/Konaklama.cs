namespace Otel_Sistemi.Entities;

public class Konaklama
{
    public int KonaklamaID { get; set; }
    public int RezervasyonID { get; set; }
    public DateTime CheckInZamani { get; set; }
    public DateTime? CheckOutZamani { get; set; }
    public int CheckInPersonelID { get; set; }
    public int? CheckOutPersonelID { get; set; }
}
