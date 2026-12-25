using System.Globalization;
using Otel_Sistemi.DTOs.Rapor;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class RaporService : IRaporService
{
    private static readonly CultureInfo TrCulture = new("tr-TR");
    private static readonly HashSet<string> GecerliIslemTipleri = new(StringComparer.OrdinalIgnoreCase)
    {
        "INSERT", "UPDATE", "DELETE"
    };

    private readonly IRaporRepository _repository;

    public RaporService(IRaporRepository repository)
    {
        _repository = repository;
    }

    public async Task<AylikRaporSonucDto> GetAylikDolulukGelirAsync(int yil, int ay)
    {
        ValidateYilAy(yil, ay);

        var satirlar = await _repository.GetAylikDolulukGelirAsync(yil, ay);

        var genelToplam = satirlar.FirstOrDefault(x =>
            string.Equals(x.OdaTipi, "GENEL TOPLAM", StringComparison.OrdinalIgnoreCase))
            ?? new AylikDolulukGelirSatirDto { OdaTipi = "GENEL TOPLAM" };

        var odaTipiSatirlari = satirlar
            .Where(x => !string.Equals(x.OdaTipi, "GENEL TOPLAM", StringComparison.OrdinalIgnoreCase))
            .ToList();

        return new AylikRaporSonucDto
        {
            Yil = yil,
            Ay = ay,
            DonemEtiketi = FormatDonem(yil, ay),
            OdaTipiDagilimi = odaTipiSatirlari,
            GenelToplam = genelToplam
        };
    }

    public async Task<GrafikTrendRaporuDto> GetAylikTrendAsync(int aySayisi = 6, int? bitisYil = null, int? bitisAy = null)
    {
        if (aySayisi < 1 || aySayisi > 24)
        {
            throw new BusinessException("Ay sayısı 1 ile 24 arasında olmalıdır.");
        }

        var bugun = DateTime.Today;
        var hedefYil = bitisYil ?? bugun.Year;
        var hedefAy = bitisAy ?? bugun.Month;
        ValidateYilAy(hedefYil, hedefAy);

        var bitisTarihi = new DateTime(hedefYil, hedefAy, 1);
        var aylar = new List<AylikTrendNoktaDto>(aySayisi);

        for (var i = aySayisi - 1; i >= 0; i--)
        {
            var donem = bitisTarihi.AddMonths(-i);
            var aylikRapor = await GetAylikDolulukGelirAsync(donem.Year, donem.Month);

            aylar.Add(new AylikTrendNoktaDto
            {
                Yil = donem.Year,
                Ay = donem.Month,
                DonemEtiketi = aylikRapor.DonemEtiketi,
                SatilanGece = aylikRapor.GenelToplam.SatilanGece,
                DolulukOrani = aylikRapor.GenelToplam.DolulukOrani,
                Gelir = aylikRapor.GenelToplam.Gelir,
                OdaTipiDagilimi = aylikRapor.OdaTipiDagilimi
            });
        }

        return new GrafikTrendRaporuDto
        {
            AySayisi = aySayisi,
            ToplamGelir = aylar.Sum(x => x.Gelir),
            ToplamSatilanGece = aylar.Sum(x => x.SatilanGece),
            OrtalamaDolulukOrani = aylar.Count > 0 ? Math.Round(aylar.Average(x => x.DolulukOrani), 2) : 0,
            Aylar = aylar
        };
    }

    public Task<DashboardOzetDto> GetDashboardOzetAsync()
    {
        var bugun = DateTime.Today;
        return _repository.GetDashboardOzetAsync(bugun.Year, bugun.Month);
    }

    public Task<IEnumerable<IslemLogDetayDto>> GetIslemLoglariAsync(
        string? tabloAdi = null,
        string? islemTipi = null,
        int limit = 50)
    {
        if (limit < 1 || limit > 500)
        {
            throw new BusinessException("Limit 1 ile 500 arasında olmalıdır.");
        }

        string? normalizedTablo = string.IsNullOrWhiteSpace(tabloAdi) ? null : tabloAdi.Trim();
        string? normalizedTip = null;
        if (!string.IsNullOrWhiteSpace(islemTipi))
        {
            normalizedTip = islemTipi.Trim().ToUpperInvariant();
            if (!GecerliIslemTipleri.Contains(normalizedTip))
            {
                throw new BusinessException("Geçersiz işlem tipi. Geçerli değerler: INSERT, UPDATE, DELETE.");
            }
        }

        return _repository.GetIslemLoglariAsync(normalizedTablo, normalizedTip, limit);
    }

    private static void ValidateYilAy(int yil, int ay)
    {
        if (yil < 2000 || yil > 2100)
        {
            throw new BusinessException("Geçerli bir yıl giriniz (2000-2100).");
        }

        if (ay < 1 || ay > 12)
        {
            throw new BusinessException("Ay değeri 1 ile 12 arasında olmalıdır.");
        }
    }

    private static string FormatDonem(int yil, int ay)
    {
        var ayAdi = TrCulture.DateTimeFormat.GetAbbreviatedMonthName(ay);
        return $"{ayAdi} {yil}";
    }
}
