using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ContentItemController : ControllerBase
{
    private readonly IContentItemService _service;

    public ContentItemController(IContentItemService service)
    {
        _service = service;
    }

    // Create a content item
    [HttpPost]
    [Authorize(Roles = "admin,instructor")]
    public async Task<IActionResult> Create([FromBody] ContentItemCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { contentItemId = created.ContentItemId }, created);
    }

    // Get single content item by ID
    [HttpGet("{contentItemId}")]
    public async Task<IActionResult> GetById(long contentItemId)
    {
        var item = await _service.GetByIdAsync(contentItemId);
        if (item == null) return NotFound();
        return Ok(item);
    }

    // Get all content items by Module
    [HttpGet("by-module/{moduleId}")]
    public async Task<IActionResult> GetByModule(long moduleId)
    {
        var items = await _service.GetByModuleAsync(moduleId);
        return Ok(items);
    }

    // Update content item
    [HttpPut("{contentItemId}")]
    [Authorize(Roles = "admin,instructor")]
    public async Task<IActionResult> Update(long contentItemId, [FromBody] ContentItemUpdateDto dto)
    {
        if (contentItemId != dto.ContentItemId)
            return BadRequest("ID mismatch");

        var updated = await _service.UpdateAsync(dto);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    // Delete content item
    [HttpDelete("{contentItemId}")]
    [Authorize(Roles = "admin,instructor")]
    public async Task<IActionResult> Delete(long contentItemId)
    {
        var deleted = await _service.DeleteAsync(contentItemId);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
