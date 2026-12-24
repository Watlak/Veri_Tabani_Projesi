using System.ComponentModel.DataAnnotations;

namespace Otel_Sistemi.DTOs.Personel;

public class PersonelDetayDto
{
    public int PersonelID { get; set; }
    public int? KullaniciID { get; set; }
    public string? KullaniciAdi { get; set; }
    public string? Eposta { get; set; }
    public bool? KullaniciAktif { get; set; }
    public string TCKimlikNo { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Departman { get; set; } = string.Empty;
    public string Gorev { get; set; } = string.Empty;
    public DateTime IseGirisTarihi { get; set; }
    public decimal Maas { get; set; }
}

public class PersonelCreateDto
{
    [Required(ErrorMessage = "TC Kimlik No zorunludur.")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "TC Kimlik No 11 haneli olmalıdır.")]
    public string TCKimlikNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50)]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Departman zorunludur.")]
    [StringLength(50)]
    public string Departman { get; set; } = string.Empty;

    [Required(ErrorMessage = "Görev zorunludur (resepsiyon, kat_gorevlisi, yonetici).")]
    public string Gorev { get; set; } = string.Empty;

    [Required(ErrorMessage = "İşe giriş tarihi zorunludur.")]
    public DateTime IseGirisTarihi { get; set; }

    [Range(0.01, 10000000, ErrorMessage = "Maaş 0'dan büyük olmalıdır.")]
    public decimal Maas { get; set; }

    // İsteğe bağlı: resepsiyon veya yönetici personeline aynı anda giriş hesabı açmak için
    [StringLength(50, MinimumLength = 3)]
    public string? KullaniciAdi { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(100)]
    public string? Eposta { get; set; }

    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    public string? Sifre { get; set; }
}

public class PersonelUpdateDto
{
    [Required(ErrorMessage = "TC Kimlik No zorunludur.")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "TC Kimlik No 11 haneli olmalıdır.")]
    public string TCKimlikNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50)]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Departman zorunludur.")]
    [StringLength(50)]
    public string Departman { get; set; } = string.Empty;

    [Required(ErrorMessage = "Görev zorunludur (resepsiyon, kat_gorevlisi, yonetici).")]
    public string Gorev { get; set; } = string.Empty;

    [Required(ErrorMessage = "İşe giriş tarihi zorunludur.")]
    public DateTime IseGirisTarihi { get; set; }

    [Range(0.01, 10000000, ErrorMessage = "Maaş 0'dan büyük olmalıdır.")]
    public decimal Maas { get; set; }
}
