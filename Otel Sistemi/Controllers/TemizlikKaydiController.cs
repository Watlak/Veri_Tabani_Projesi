using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel_Sistemi.DTOs.Temizlik;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "yonetici,resepsiyon")]
public class TemizlikKaydiController : ControllerBase
{
    private readonly ITemizlikKaydiService _service;

    public TemizlikKaydiController(ITemizlikKaydiService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TemizlikKaydiDetayDto>>> GetAll(
        [FromQuery] int? odaId = null,
        [FromQuery] string? durum = null)
    {
        return Ok(await _service.GetAllAsync(odaId, durum));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TemizlikKaydiDetayDto>> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<TemizlikKaydiDetayDto>> Create([FromBody] TemizlikKaydiCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.TemizlikKaydiID }, created);
    }

    [HttpPatch("{id:int}/durum")]
    public async Task<ActionResult<TemizlikKaydiDetayDto>> UpdateDurum(int id, [FromBody] TemizlikDurumGuncelleDto dto)
    {
        return Ok(await _service.UpdateDurumAsync(id, dto.Durum));
    }
}
