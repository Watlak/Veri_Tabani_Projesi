using System.ComponentModel.DataAnnotations;

namespace Otel_Sistemi.DTOs.Misafir;

public class MisafirCreateUpdateDto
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
}
