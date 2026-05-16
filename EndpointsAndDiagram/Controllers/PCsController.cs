using EndpointsAndDiagram.DTOs;
using EndpointsAndDiagram.Services;
using Microsoft.AspNetCore.Mvc;

namespace EndpointsAndDiagram.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PCsController : ControllerBase
{
    private readonly IPCService _pcService;

    public PCsController(IPCService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPCs()
    {
        var pcs = await _pcService.GetAllPCsAsync();
        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetPCComponents(int id)
    {
        var result = await _pcService.GetPCWithComponentsAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePC([FromBody] PCRequestDto request)
    {
        var createdPc = await _pcService.CreatePCAsync(request);
        return CreatedAtAction(nameof(GetAllPCs), new { id = createdPc.Id }, createdPc);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePC(int id, [FromBody] PCRequestDto request)
    {
        var isUpdated = await _pcService.UpdatePCAsync(id, request);
        if (!isUpdated) return NotFound();
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePC(int id)
    {
        var isDeleted = await _pcService.DeletePCAsync(id);
        if (!isDeleted) return NotFound();
        return NoContent();
    }
}