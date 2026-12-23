using System.ComponentModel.DataAnnotations;

namespace Otel_Sistemi.DTOs.Auth;

public class LoginRequestDto
{
    [Required(ErrorMessage = "Kullanıcı adı veya e-posta zorunludur.")]
    public string KullaniciAdiVeyaEposta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Sifre { get; set; } = string.Empty;
}

public class RegisterRequestDto
{
    [StringLength(11, MinimumLength = 11, ErrorMessage = "TC Kimlik No 11 haneli olmalıdır.")]
    public string? TCKimlikNo { get; set; }

    [StringLength(20, ErrorMessage = "Pasaport No en fazla 20 karakter olabilir.")]
    public string? PasaportNo { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50)]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [StringLength(20)]
    public string Telefon { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(100)]
    public string Eposta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    public DateTime DogumTarihi { get; set; }

    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı en az 3 karakter olmalıdır.")]
    public string KullaniciAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    public string Sifre { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime BitisZamani { get; set; }
    public UserInfoDto Kullanici { get; set; } = new();
}

public class UserInfoDto
{
    public int KullaniciID { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public int? MisafirID { get; set; }
    public int? PersonelID { get; set; }
}

public class KullaniciAuthRecord
{
    public int KullaniciID { get; set; }
    public int RolID { get; set; }
    public string RolAdi { get; set; } = string.Empty;
    public int? MisafirID { get; set; }
    public int? PersonelID { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string SifreHash { get; set; } = string.Empty;
    public bool Aktif { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
}
