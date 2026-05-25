using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _pcService.GetAllAsync());
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetByIdWithComponents([FromRoute] int id)
    {
        var pc = await _pcService.GetByIdWithComponentsAsync(id);

        if (pc is null)
        {
            return NotFound($"Pc with id {id} not found");
        }

        return Ok(pc);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreatePcDto dto)
    {
        var pc = await _pcService.CreateAsync(dto);

        return Created($"api/pcs/{pc.Id}", pc);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdatePcDto dto)
    {
        var pc = await _pcService.UpdateAsync(id, dto);

        if (pc is null)
        {
            return NotFound($"Pc with id {id} not found");
        }

        return Ok(pc);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var deleted = await _pcService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound($"Pc with id {id} not found");
        }

        return NoContent();
    }
}