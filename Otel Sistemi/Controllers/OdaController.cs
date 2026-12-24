using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel_Sistemi.DTOs.Oda;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "yonetici,resepsiyon")]
public class OdaController : ControllerBase
{
    private readonly IOdaService _service;

    public OdaController(IOdaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OdaDetayDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("durumlar")]
    public async Task<ActionResult<IEnumerable<OdaDurumViewDto>>> GetOdaDurumlari()
    {
        // Veritabanındaki vw_OdaDurumu görünümünden güncel oda durumunu ve son temizlik tarihini getirir
        return Ok(await _service.GetOdaDurumlariAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OdaDetayDto>> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }

    [HttpPost]
    [Authorize(Roles = "yonetici")]
    public async Task<ActionResult<OdaDetayDto>> Create([FromBody] OdaCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.OdaID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "yonetici")]
    public async Task<ActionResult<OdaDetayDto>> Update(int id, [FromBody] OdaUpdateDto dto)
    {
        return Ok(await _service.UpdateAsync(id, dto));
    }

    [HttpPatch("{id:int}/durum")]
    public async Task<ActionResult<OdaDetayDto>> UpdateDurum(int id, [FromBody] OdaDurumGuncelleDto dto)
    {
        return Ok(await _service.UpdateDurumAsync(id, dto.Durum));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "yonetici")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
