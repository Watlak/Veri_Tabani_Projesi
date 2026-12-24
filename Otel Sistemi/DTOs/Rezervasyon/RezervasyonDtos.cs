using System.ComponentModel.DataAnnotations;

namespace Otel_Sistemi.DTOs.Rezervasyon;

public class BosOdaDto
{
    public int OdaID { get; set; }
    public string OdaNo { get; set; } = string.Empty;
    public int Kat { get; set; }
    public string TipAdi { get; set; } = string.Empty;
    public int Kapasite { get; set; }
    public decimal ToplamUcret { get; set; }
}

public class RezervasyonCreateDto
{
    // Misafir kendi rezervasyonunu yaparken boş bırakabilir (JWT'den alınır).
    // Resepsiyon veya yönetici adına rezervasyon açarken zorunludur.
    public int? MisafirID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir oda seçiniz.")]
    public int OdaID { get; set; }

    [Required(ErrorMessage = "Giriş tarihi zorunludur.")]
    public DateTime GirisTarihi { get; set; }

    [Required(ErrorMessage = "Çıkış tarihi zorunludur.")]
    public DateTime CikisTarihi { get; set; }

    [Range(1, 20, ErrorMessage = "Kişi sayısı en az 1 olmalıdır.")]
    public int KisiSayisi { get; set; }
}

public class RezervasyonDetayDto
{
    public int RezervasyonID { get; set; }
    public string RezervasyonKodu { get; set; } = string.Empty;
    public int MisafirID { get; set; }
    public string MisafirAdSoyad { get; set; } = string.Empty;
    public string MisafirEposta { get; set; } = string.Empty;
    public string MisafirTelefon { get; set; } = string.Empty;
    public int OdaID { get; set; }
    public string OdaNo { get; set; } = string.Empty;
    public int OdaTipiID { get; set; }
    public string TipAdi { get; set; } = string.Empty;
    public int KullaniciID { get; set; }
    public DateTime GirisTarihi { get; set; }
    public DateTime CikisTarihi { get; set; }
    public int KisiSayisi { get; set; }
    public string Durum { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
    public decimal TahminiOdaUcreti { get; set; }
    public int? KonaklamaID { get; set; }
    public DateTime? CheckInZamani { get; set; }
    public DateTime? CheckOutZamani { get; set; }
}

public class RezervasyonOnaySonucDto
{
    public RezervasyonDetayDto Rezervasyon { get; set; } = new();
    public bool EpostaGonderildi { get; set; }
    public string EpostaDurumu { get; set; } = string.Empty;
}

public class GecmisKonaklamaDto
{
    public int KonaklamaID { get; set; }
    public int RezervasyonID { get; set; }
    public string RezervasyonKodu { get; set; } = string.Empty;
    public string OdaNo { get; set; } = string.Empty;
    public string TipAdi { get; set; } = string.Empty;
    public DateTime GirisTarihi { get; set; }
    public DateTime CikisTarihi { get; set; }
    public DateTime CheckInZamani { get; set; }
    public DateTime? CheckOutZamani { get; set; }
    public decimal ToplamOdenen { get; set; }
    public decimal ToplamHizmet { get; set; }
    public string RezervasyonDurumu { get; set; } = string.Empty;
}
