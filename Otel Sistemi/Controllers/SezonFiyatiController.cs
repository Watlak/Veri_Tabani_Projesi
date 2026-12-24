using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel_Sistemi.DTOs.SezonFiyati;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "yonetici,resepsiyon")]
public class SezonFiyatiController : ControllerBase
{
    private readonly ISezonFiyatiService _service;

    public SezonFiyatiController(ISezonFiyatiService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SezonFiyatiDetayDto>>> GetAll([FromQuery] int? odaTipiId = null)
    {
        return Ok(await _service.GetAllAsync(odaTipiId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SezonFiyatiDetayDto>> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }

    [HttpPost]
    [Authorize(Roles = "yonetici")]
    public async Task<ActionResult<SezonFiyatiDetayDto>> Create([FromBody] SezonFiyatiCreateUpdateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.SezonFiyatiID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "yonetici")]
    public async Task<ActionResult<SezonFiyatiDetayDto>> Update(int id, [FromBody] SezonFiyatiCreateUpdateDto dto)
    {
        return Ok(await _service.UpdateAsync(id, dto));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "yonetici")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
