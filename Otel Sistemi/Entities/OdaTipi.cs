namespace Otel_Sistemi.Entities;

public class OdaTipi
{
    public int OdaTipiID { get; set; }
    public string TipAdi { get; set; } = string.Empty;
    public int Kapasite { get; set; }
    public string? Aciklama { get; set; }
    public decimal TabanFiyat { get; set; }
}
