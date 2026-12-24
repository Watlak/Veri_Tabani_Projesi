using System.ComponentModel.DataAnnotations;

namespace Otel_Sistemi.DTOs.Oda;

public class OdaDetayDto
{
    public int OdaID { get; set; }
    public int OdaTipiID { get; set; }
    public string TipAdi { get; set; } = string.Empty;
    public int Kapasite { get; set; }
    public decimal TabanFiyat { get; set; }
    public string OdaNo { get; set; } = string.Empty;
    public int Kat { get; set; }
    public string Durum { get; set; } = string.Empty;
}

public class OdaDurumViewDto
{
    public int OdaID { get; set; }
    public string OdaNo { get; set; } = string.Empty;
    public int Kat { get; set; }
    public string TipAdi { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public DateTime? SonTemizlikTarihi { get; set; }
}

public class OdaCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir oda tipi seçiniz.")]
    public int OdaTipiID { get; set; }

    [Required(ErrorMessage = "Oda numarası zorunludur.")]
    [StringLength(10, ErrorMessage = "Oda numarası en fazla 10 karakter olabilir.")]
    public string OdaNo { get; set; } = string.Empty;

    [Range(-5, 100, ErrorMessage = "Geçerli bir kat numarası giriniz.")]
    public int Kat { get; set; }

    [Required(ErrorMessage = "Oda durumu zorunludur.")]
    public string Durum { get; set; } = "bos";
}

public class OdaUpdateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir oda tipi seçiniz.")]
    public int OdaTipiID { get; set; }

    [Required(ErrorMessage = "Oda numarası zorunludur.")]
    [StringLength(10, ErrorMessage = "Oda numarası en fazla 10 karakter olabilir.")]
    public string OdaNo { get; set; } = string.Empty;

    [Range(-5, 100, ErrorMessage = "Geçerli bir kat numarası giriniz.")]
    public int Kat { get; set; }

    [Required(ErrorMessage = "Oda durumu zorunludur.")]
    public string Durum { get; set; } = "bos";
}

public class OdaDurumGuncelleDto
{
    [Required(ErrorMessage = "Oda durumu zorunludur.")]
    public string Durum { get; set; } = string.Empty;
}
