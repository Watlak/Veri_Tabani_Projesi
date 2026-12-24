using System.ComponentModel.DataAnnotations;

namespace Otel_Sistemi.DTOs.EkHizmet;

public class EkHizmetCreateUpdateDto
{
    [Required(ErrorMessage = "Hizmet adı zorunludur.")]
    [StringLength(60, ErrorMessage = "Hizmet adı en fazla 60 karakter olabilir.")]
    public string HizmetAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori zorunludur.")]
    [StringLength(30, ErrorMessage = "Kategori en fazla 30 karakter olabilir.")]
    public string Kategori { get; set; } = string.Empty;

    [Range(0, 1000000, ErrorMessage = "Birim fiyat 0 veya daha büyük olmalıdır.")]
    public decimal BirimFiyat { get; set; }
}
