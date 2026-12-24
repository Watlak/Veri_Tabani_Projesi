using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel_Sistemi.DTOs.EkHizmet;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EkHizmetController : ControllerBase
{
    private readonly IEkHizmetService _service;

    public EkHizmetController(IEkHizmetService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EkHizmet>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EkHizmet>> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }

    [HttpPost]
    [Authorize(Roles = "yonetici")]
    public async Task<ActionResult<EkHizmet>> Create([FromBody] EkHizmetCreateUpdateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.EkHizmetID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "yonetici")]
    public async Task<ActionResult<EkHizmet>> Update(int id, [FromBody] EkHizmetCreateUpdateDto dto)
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
