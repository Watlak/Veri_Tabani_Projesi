using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Otel_Sistemi.DTOs.Misafir;
using Otel_Sistemi.Entities;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Helpers;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MisafirController : ControllerBase
{
    private readonly IMisafirService _service;

    public MisafirController(IMisafirService service)
    {
        _service = service;
    }

    [HttpGet("profil")]
    [Authorize(Roles = "misafir")]
    public async Task<ActionResult<Misafir>> GetMyProfile()
    {
        var misafirId = User.GetMisafirId()
            ?? throw new BusinessException("Bu kullanıcıya bağlı misafir profili bulunamadı.", StatusCodes.Status404NotFound);

        return Ok(await _service.GetByIdAsync(misafirId));
    }

    [HttpPut("profil")]
    [Authorize(Roles = "misafir")]
    public async Task<ActionResult<Misafir>> UpdateMyProfile([FromBody] MisafirCreateUpdateDto dto)
    {
        var misafirId = User.GetMisafirId()
            ?? throw new BusinessException("Bu kullanıcıya bağlı misafir profili bulunamadı.", StatusCodes.Status404NotFound);

        return Ok(await _service.UpdateAsync(misafirId, dto));
    }

    [HttpGet]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<IEnumerable<Misafir>>> GetAll([FromQuery] string? arama = null)
    {
        return Ok(await _service.GetAllAsync(arama));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<Misafir>> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }

    [HttpPost]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<Misafir>> Create([FromBody] MisafirCreateUpdateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.MisafirID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "yonetici,resepsiyon")]
    public async Task<ActionResult<Misafir>> Update(int id, [FromBody] MisafirCreateUpdateDto dto)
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
