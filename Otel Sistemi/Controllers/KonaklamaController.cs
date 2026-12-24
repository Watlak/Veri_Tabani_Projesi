using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel_Sistemi.DTOs.Konaklama;
using Otel_Sistemi.Helpers;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class KonaklamaController : ControllerBase
{
    private readonly IKonaklamaService _service;

    public KonaklamaController(IKonaklamaService service)
    {
        _service = service;
    }

    [HttpGet("bugun-giris-cikis")]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<IEnumerable<BugunGirisCikisViewDto>>> GetBugunGirisCikis()
    {
        // Veritabanındaki vw_BugunGirisCikis görünümünü çağırır
        return Ok(await _service.GetBugunGirisCikisAsync());
    }

    [HttpGet]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<IEnumerable<KonaklamaListeDto>>> GetAll([FromQuery] bool sadeceAktif = false)
    {
        return Ok(await _service.GetAllAsync(sadeceAktif));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<KonaklamaDetayDto>> GetDetail(int id)
    {
        return Ok(await _service.GetDetailAsync(id, User.GetRol(), User.GetMisafirId()));
    }

    [HttpGet("{id:int}/tutar")]
    public async Task<ActionResult<KonaklamaTutarDto>> HesaplaTutar(int id)
    {
        // Veritabanındaki sp_KonaklamaTutariHesapla saklı prosedürünü çağırır
        return Ok(await _service.HesaplaTutarAsync(id, User.GetRol(), User.GetMisafirId()));
    }

    [HttpPost("check-in")]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<KonaklamaDetayDto>> CheckIn([FromBody] CheckInRequestDto dto)
    {
        var result = await _service.CheckInAsync(dto, User.GetKullaniciId(), User.GetPersonelId());
        return CreatedAtAction(nameof(GetDetail), new { id = result.Bilgi.KonaklamaID }, result);
    }

    [HttpPost("{id:int}/hizmet")]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<KonaklamaDetayDto>> HizmetEkle(int id, [FromBody] HizmetEkleRequestDto dto)
    {
        return Ok(await _service.HizmetEkleAsync(id, dto, User.GetKullaniciId()));
    }

    [HttpPost("{id:int}/check-out")]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<KonaklamaTutarDto>> CheckOut(int id, [FromBody] CheckOutRequestDto dto)
    {
        // Veritabanındaki sp_CheckOut (TRANSACTION + ROLLBACK) prosedürünü çağırır
        return Ok(await _service.CheckOutAsync(id, dto, User.GetKullaniciId(), User.GetPersonelId()));
    }
}
