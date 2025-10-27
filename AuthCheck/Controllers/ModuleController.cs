using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ModuleController : ControllerBase
{
    private readonly IModuleService _service;

    public ModuleController(IModuleService service)
    {
        _service = service;
    }

    // Get all modules for a course
    [HttpGet("by-course/{courseId}")]
    public async Task<IActionResult> GetModulesForCourse(long courseId)
    {
        var modules = await _service.GetModulesByCourseIdAsync(courseId);
        return Ok(modules); // List<ModuleReadDto>
    }

    // Get one module by ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetModule(long id)
    {
        var module = await _service.GetModuleByIdAsync(id);
        if (module == null) return NotFound();
        return Ok(module); // ModuleReadDto
    }

    // Create a new module
    [HttpPost]
    [Authorize(Roles = "admin,instructor")]
    public async Task<IActionResult> CreateModule([FromBody] ModuleCreateDto dto)
    {
        var created = await _service.CreateModuleAsync(dto); // Returns ModuleReadDto
        return CreatedAtAction(nameof(GetModule), new { id = created.ModuleId }, created);
    }

    // Update a module
    [HttpPut("{id}")]
    [Authorize(Roles = "admin,instructor")]
    public async Task<IActionResult> UpdateModule(long id, [FromBody] ModuleUpdateDto dto)
    {
        if (id != dto.ModuleId) return BadRequest();
        var updated = await _service.UpdateModuleAsync(dto); // Returns ModuleReadDto
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    // Delete a module
    [HttpDelete("{id}")]
    [Authorize(Roles = "admin,instructor")]
    public async Task<IActionResult> DeleteModule(long id)
    {
        var success = await _service.DeleteModuleAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }
}
