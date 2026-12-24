using System.ComponentModel.DataAnnotations;

namespace Otel_Sistemi.DTOs.OdaTipi;

public class OdaTipiCreateUpdateDto
{
    [Required(ErrorMessage = "Tip adı zorunludur.")]
    [StringLength(30, ErrorMessage = "Tip adı en fazla 30 karakter olabilir.")]
    public string TipAdi { get; set; } = string.Empty;

    [Range(1, 20, ErrorMessage = "Kapasite 1 ile 20 arasında olmalıdır.")]
    public int Kapasite { get; set; }

    [StringLength(255, ErrorMessage = "Açıklama en fazla 255 karakter olabilir.")]
    public string? Aciklama { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Taban fiyat 0'dan büyük olmalıdır.")]
    public decimal TabanFiyat { get; set; }
}
