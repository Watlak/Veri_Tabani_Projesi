using System.ComponentModel.DataAnnotations;

namespace Otel_Sistemi.DTOs.SezonFiyati;

public class SezonFiyatiDetayDto
{
    public int SezonFiyatiID { get; set; }
    public int OdaTipiID { get; set; }
    public string TipAdi { get; set; } = string.Empty;
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public decimal GecelikFiyat { get; set; }
}

public class SezonFiyatiCreateUpdateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir oda tipi seçiniz.")]
    public int OdaTipiID { get; set; }

    [Required(ErrorMessage = "Başlangıç tarihi zorunludur.")]
    public DateTime BaslangicTarihi { get; set; }

    [Required(ErrorMessage = "Bitiş tarihi zorunludur.")]
    public DateTime BitisTarihi { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Gecelik fiyat 0'dan büyük olmalıdır.")]
    public decimal GecelikFiyat { get; set; }
}
