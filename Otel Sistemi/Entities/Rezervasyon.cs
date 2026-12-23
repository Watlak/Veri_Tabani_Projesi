namespace Otel_Sistemi.Entities;

public class Rezervasyon
{
    public int RezervasyonID { get; set; }
    public string RezervasyonKodu { get; set; } = string.Empty;
    public int MisafirID { get; set; }
    public int OdaID { get; set; }
    public int KullaniciID { get; set; }
    public DateTime GirisTarihi { get; set; }
    public DateTime CikisTarihi { get; set; }
    public int KisiSayisi { get; set; }
    public string Durum { get; set; } = "beklemede";
    public DateTime OlusturmaTarihi { get; set; }
}
