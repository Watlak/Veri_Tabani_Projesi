using System.ComponentModel.DataAnnotations;

namespace Otel_Sistemi.DTOs.Konaklama;

public class BugunGirisCikisViewDto
{
    public string IslemTipi { get; set; } = string.Empty;
    public int RezervasyonID { get; set; }
    public string RezervasyonKodu { get; set; } = string.Empty;
    public int? KonaklamaID { get; set; }
    public string Misafir { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string OdaNo { get; set; } = string.Empty;
    public string TipAdi { get; set; } = string.Empty;
    public DateTime GirisTarihi { get; set; }
    public DateTime CikisTarihi { get; set; }
    public int KisiSayisi { get; set; }
    public string KonaklamaDurumu { get; set; } = string.Empty;
}

public class CheckInRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir rezervasyon seçiniz.")]
    public int RezervasyonID { get; set; }

    // Boş bırakılırsa giriş yapan resepsiyon/yönetici personelinin ID'si JWT'den alınır.
    public int? PersonelID { get; set; }
}

public class HizmetEkleRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir ek hizmet seçiniz.")]
    public int EkHizmetID { get; set; }

    [Range(1, 100, ErrorMessage = "Adet en az 1 olmalıdır.")]
    public int Adet { get; set; } = 1;
}

public class CheckOutRequestDto
{
    // Geçersiz bir değer gönderildiğinde (örn. "bitcoin") sp_CheckOut içindeki TRANSACTION + ROLLBACK tetiklenir.
    [Required(ErrorMessage = "Ödeme yöntemi zorunludur (nakit, kart).")]
    public string OdemeYontemi { get; set; } = string.Empty;

    // Boş bırakılırsa giriş yapan resepsiyon/yönetici personelinin ID'si JWT'den alınır.
    public int? PersonelID { get; set; }
}

public class KonaklamaTutarDto
{
    public int KonaklamaID { get; set; }
    public decimal OdaUcreti { get; set; }
    public decimal HizmetUcreti { get; set; }
    public decimal ToplamTutar { get; set; }
    public decimal Odenen { get; set; }
    public decimal KalanTutar { get; set; }
}

public class KonaklamaHizmetiDetayDto
{
    public int KonaklamaHizmetiID { get; set; }
    public int KonaklamaID { get; set; }
    public int EkHizmetID { get; set; }
    public string HizmetAdi { get; set; } = string.Empty;
    public string Kategori { get; set; } = string.Empty;
    public int Adet { get; set; }
    public decimal UygulananBirimFiyat { get; set; }
    public decimal AraToplam => Adet * UygulananBirimFiyat;
    public DateTime Tarih { get; set; }
}

public class OdemeDetayDto
{
    public int OdemeID { get; set; }
    public int KonaklamaID { get; set; }
    public int? AlanKullaniciID { get; set; }
    public string? AlanKullaniciAdi { get; set; }
    public decimal Tutar { get; set; }
    public string OdemeYontemi { get; set; } = string.Empty;
    public DateTime OdemeTarihi { get; set; }
}

public class KonaklamaListeDto
{
    public int KonaklamaID { get; set; }
    public int RezervasyonID { get; set; }
    public string RezervasyonKodu { get; set; } = string.Empty;
    public int MisafirID { get; set; }
    public string MisafirAdSoyad { get; set; } = string.Empty;
    public string MisafirTelefon { get; set; } = string.Empty;
    public int OdaID { get; set; }
    public string OdaNo { get; set; } = string.Empty;
    public string TipAdi { get; set; } = string.Empty;
    public string OdaDurumu { get; set; } = string.Empty;
    public DateTime GirisTarihi { get; set; }
    public DateTime CikisTarihi { get; set; }
    public DateTime CheckInZamani { get; set; }
    public DateTime? CheckOutZamani { get; set; }
    public string CheckInPersonel { get; set; } = string.Empty;
    public string? CheckOutPersonel { get; set; }
    public string RezervasyonDurumu { get; set; } = string.Empty;
}

public class KonaklamaDetayDto
{
    public KonaklamaListeDto Bilgi { get; set; } = new();
    public KonaklamaTutarDto TutarOzeti { get; set; } = new();
    public List<KonaklamaHizmetiDetayDto> Hizmetler { get; set; } = [];
    public List<OdemeDetayDto> Odemeler { get; set; } = [];
}
