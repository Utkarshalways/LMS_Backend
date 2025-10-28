using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AssignmentController : ControllerBase
{
    private readonly IAssignmentService _service;

    public AssignmentController(IAssignmentService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(Roles = "admin,instructor")]
    public async Task<IActionResult> Create([FromBody] AssignmentCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.AssignmentId }, created);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-module/{ModuleId}")]
    public async Task<IActionResult> GetByCourse(long ModuleId)
    {
        var results = await _service.GetByCourseAsync(ModuleId);
        return Ok(results);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin,instructor")]
    public async Task<IActionResult> Update(long id, [FromBody] AssignmentUpdateDto dto)
    {
        if (id != dto.AssignmentId) return BadRequest();
        var updated = await _service.UpdateAsync(dto);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin,instructor")]
    public async Task<IActionResult> Delete(long id)
    {
        var success = await _service.DeleteAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }



}
