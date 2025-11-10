using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AssignmentSubmissionController : ControllerBase
{
    private readonly IAssignmentSubmissionService _service;

    public AssignmentSubmissionController(IAssignmentSubmissionService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(Roles = "admin,instructor,student")]
    public async Task<IActionResult> Submit([FromBody] AssignmentSubmissionCreateDto dto)
    {
        var created = await _service.CreateSubmissionAsync(dto);
        return CreatedAtAction(nameof(GetSubmission), new { id = created.SubmissionId }, created);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "admin, instructor, student")]
    public async Task<IActionResult> GetSubmission(long id)
    {
        var result = await _service.GetSubmissionAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-assignment/{assignmentId}")]
    [Authorize(Roles = "admin, instructor")]
    public async Task<IActionResult> GetByAssignment(long assignmentId)
    {
        var results = await _service.GetByAssignmentAsync(assignmentId);
        return Ok(results);
    }

    [HttpGet("by-user/{userId}")]
    [Authorize(Roles = "admin, instructor, student")]
    public async Task<IActionResult> GetByUser(Guid userId)
    {
        var results = await _service.GetByUserAsync(userId);
        return Ok(results);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "student")]
    public async Task<IActionResult> UpdateSubmission(long id, [FromBody] AssignmentSubmissionUpdateDto dto)
    {
        if (id != dto.SubmissionId) return BadRequest();
        var updated = await _service.UpdateSubmissionAsync(dto);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpPut("{id}/grade")]
    [Authorize(Roles = "admin, instructor")]
    public async Task<IActionResult> GradeSubmission(long id, [FromBody] GradeUpdateDto dto)
    {
        if (id != dto.SubmissionId) return BadRequest();
        var graded = await _service.GradeSubmissionAsync(dto);
        if (graded == null) return NotFound();
        return Ok(graded);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin, instructor, student")]
    public async Task<IActionResult> DeleteSubmission(long id)
    {
        var success = await _service.DeleteSubmissionAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }
}
