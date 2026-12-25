using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel_Sistemi.DTOs.Rapor;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "yonetici")]
public class RaporController : ControllerBase
{
    private readonly IRaporService _service;

    public RaporController(IRaporService service)
    {
        _service = service;
    }

    [HttpGet("aylik-doluluk-gelir")]
    public async Task<ActionResult<AylikRaporSonucDto>> GetAylikDolulukGelir(
        [FromQuery] int? yil = null,
        [FromQuery] int? ay = null)
    {
        // Veritabanındaki sp_AylikDolulukGelirRaporu saklı prosedürünü çağırır
        var bugun = DateTime.Today;
        return Ok(await _service.GetAylikDolulukGelirAsync(yil ?? bugun.Year, ay ?? bugun.Month));
    }

    [HttpGet("trend")]
    public async Task<ActionResult<GrafikTrendRaporuDto>> GetAylikTrend(
        [FromQuery] int aySayisi = 6,
        [FromQuery] int? bitisYil = null,
        [FromQuery] int? bitisAy = null)
    {
        // Grafik görselleştirmesi için son N ayın doluluk ve gelir serisini üretir
        return Ok(await _service.GetAylikTrendAsync(aySayisi, bitisYil, bitisAy));
    }

    [HttpGet("ozet")]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<DashboardOzetDto>> GetDashboardOzet()
    {
        return Ok(await _service.GetDashboardOzetAsync());
    }

    [HttpGet("islem-log")]
    public async Task<ActionResult<IEnumerable<IslemLogDetayDto>>> GetIslemLoglari(
        [FromQuery] string? tabloAdi = null,
        [FromQuery] string? islemTipi = null,
        [FromQuery] int limit = 50)
    {
        // Trigger'lar tarafından doldurulan IslemLog tablosunu listeler
        return Ok(await _service.GetIslemLoglariAsync(tabloAdi, islemTipi, limit));
    }
}
