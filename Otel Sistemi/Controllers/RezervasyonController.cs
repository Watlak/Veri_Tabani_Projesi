using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel_Sistemi.DTOs.Rezervasyon;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Helpers;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RezervasyonController : ControllerBase
{
    private readonly IRezervasyonService _service;

    public RezervasyonController(IRezervasyonService service)
    {
        _service = service;
    }

    [HttpGet("bos-odalar")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<BosOdaDto>>> GetBosOdalar(
        [FromQuery] DateTime girisTarihi,
        [FromQuery] DateTime cikisTarihi,
        [FromQuery] int? odaTipiId = null)
    {
        // Veritabanındaki sp_BosOdalariListele saklı prosedürünü çağırır
        return Ok(await _service.GetBosOdalarAsync(girisTarihi, cikisTarihi, odaTipiId));
    }

    [HttpGet("benim")]
    [Authorize(Roles = "misafir")]
    public async Task<ActionResult<IEnumerable<RezervasyonDetayDto>>> GetMyReservations()
    {
        var misafirId = User.GetMisafirId()
            ?? throw new BusinessException("Bu kullanıcıya bağlı misafir profili bulunamadı.", StatusCodes.Status404NotFound);

        return Ok(await _service.GetMyReservationsAsync(misafirId));
    }

    [HttpGet("gecmis-konaklamalar")]
    [Authorize(Roles = "misafir")]
    public async Task<ActionResult<IEnumerable<GecmisKonaklamaDto>>> GetMyPastStays()
    {
        var misafirId = User.GetMisafirId()
            ?? throw new BusinessException("Bu kullanıcıya bağlı misafir profili bulunamadı.", StatusCodes.Status404NotFound);

        return Ok(await _service.GetMyPastStaysAsync(misafirId));
    }

    [HttpGet]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<IEnumerable<RezervasyonDetayDto>>> GetAll(
        [FromQuery] string? durum = null,
        [FromQuery] int? misafirId = null,
        [FromQuery] int? odaId = null,
        [FromQuery] DateTime? baslangic = null,
        [FromQuery] DateTime? bitis = null)
    {
        return Ok(await _service.GetAllAsync(durum, misafirId, odaId, baslangic, bitis));
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<RezervasyonDetayDto>> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id, User.GetRol(), User.GetMisafirId()));
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RezervasyonDetayDto>> Create([FromBody] RezervasyonCreateDto dto)
    {
        var created = await _service.CreateAsync(dto, User.GetKullaniciId(), User.GetRol(), User.GetMisafirId());
        return CreatedAtAction(nameof(GetById), new { id = created.RezervasyonID }, created);
    }

    [HttpPost("{id:int}/onayla")]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<RezervasyonOnaySonucDto>> Confirm(int id)
    {
        // sp_RezervasyonOnayla çağrılır ve onay sonrası misafire SMTP üzerinden e-posta bildirimi gönderilir
        return Ok(await _service.ConfirmAsync(id, User.GetKullaniciId()));
    }

    [HttpPost("{id:int}/iptal")]
    [Authorize]
    public async Task<ActionResult<RezervasyonDetayDto>> Cancel(int id)
    {
        return Ok(await _service.CancelAsync(id, User.GetKullaniciId(), User.GetRol(), User.GetMisafirId()));
    }
}
