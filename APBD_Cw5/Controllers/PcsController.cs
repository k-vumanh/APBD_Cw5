namespace APBD_Cw5.Controllers;
using Microsoft.AspNetCore.Mvc;
using APBD_Cw5.DTOs;
using APBD_Cw5.Services;

[ApiController]
[Route("api/[controller]")]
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
        var pcs = await _pcService.GetAllAsync();
        return Ok(pcs);
    }
    
    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetByIdWithComponents(int id)
    {
        var pc = await _pcService.GetByIdWithComponentsAsync(id);
        if (pc == null)
        {
            return NotFound();
        }
        return Ok(pc);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PcCreateUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var createdPc = await _pcService.CreateAsync(dto);
        
        return CreatedAtAction(nameof(GetAll), new { id = createdPc.Id }, createdPc);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PcCreateUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var isUpdated = await _pcService.UpdateAsync(id, dto);
        if (!isUpdated)
        {
            return NotFound();
        }

        return Ok();
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var isDeleted = await _pcService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}