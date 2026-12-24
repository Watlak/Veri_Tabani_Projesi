using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel_Sistemi.DTOs.Personel;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "yonetici,resepsiyon")]
public class PersonelController : ControllerBase
{
    private readonly IPersonelService _service;

    public PersonelController(IPersonelService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PersonelDetayDto>>> GetAll([FromQuery] string? gorev = null)
    {
        return Ok(await _service.GetAllAsync(gorev));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PersonelDetayDto>> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }

    [HttpPost]
    [Authorize(Roles = "yonetici")]
    public async Task<ActionResult<PersonelDetayDto>> Create([FromBody] PersonelCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.PersonelID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "yonetici")]
    public async Task<ActionResult<PersonelDetayDto>> Update(int id, [FromBody] PersonelUpdateDto dto)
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
