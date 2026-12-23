namespace Otel_Sistemi.Entities;

public class Oda
{
    public int OdaID { get; set; }
    public int OdaTipiID { get; set; }
    public string OdaNo { get; set; } = string.Empty;
    public int Kat { get; set; }
    public string Durum { get; set; } = "bos";
}
