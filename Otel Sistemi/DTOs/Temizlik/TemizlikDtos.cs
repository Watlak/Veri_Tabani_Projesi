using System.ComponentModel.DataAnnotations;

namespace Otel_Sistemi.DTOs.Temizlik;

public class TemizlikKaydiDetayDto
{
    public int TemizlikKaydiID { get; set; }
    public int OdaID { get; set; }
    public string OdaNo { get; set; } = string.Empty;
    public int PersonelID { get; set; }
    public string PersonelAdSoyad { get; set; } = string.Empty;
    public DateTime TemizlikTarihi { get; set; }
    public string Durum { get; set; } = string.Empty;
}

public class TemizlikKaydiCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir oda seçiniz.")]
    public int OdaID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir personel seçiniz.")]
    public int PersonelID { get; set; }

    [Required(ErrorMessage = "Temizlik durumu zorunludur (bekliyor, devam_ediyor, tamamlandi).")]
    public string Durum { get; set; } = "bekliyor";
}

public class TemizlikDurumGuncelleDto
{
    [Required(ErrorMessage = "Temizlik durumu zorunludur (bekliyor, devam_ediyor, tamamlandi).")]
    public string Durum { get; set; } = string.Empty;
}
