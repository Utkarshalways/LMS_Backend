using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCheck.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _service;

        public EnrollmentController(IEnrollmentService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "admin,instructor,student")]
        public async Task<IActionResult> Create([FromBody] EnrollmentCreateDto dto)
        {
            var userRole = User.Claims.FirstOrDefault(c => c.Type == "role" || c.Type.Contains("role", StringComparison.OrdinalIgnoreCase))?.Value;

            // Students can only create "pending" enrollment    
            if (userRole == "student" && dto.Status.ToLower() != "pending")
                return Forbid("Students can only request pending enrollment!");

            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.EnrollmentId }, created);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("by-course/{courseId}")]
        public async Task<IActionResult> GetByCourse(long courseId)
        {
            var results = await _service.GetByCourseAsync(courseId);
            return Ok(results);
        }

        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetByUser(Guid userId)
        {
            var results = await _service.GetByUserAsync(userId);
            return Ok(results);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> Update(long id, [FromBody] EnrollmentUpdateDto dto)
        {
            if (id != dto.EnrollmentId) return BadRequest();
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

        [HttpGet("pending-requests/my-courses")]
        [Authorize(Roles = "instructor,admin")]
        public async Task<IActionResult> GetMyPendingEnrollmentRequests()
        {
            var username = User.Identity.Name;
            if (username == null)
            {
                return BadRequest();
            }

            // Grab role claims
            var userRoles = User.Claims
                .Where(c => c.Type == "role" || c.Type.Contains("role", StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Value)
                .ToList();


        IEnumerable<EnrollmentReadDto> pending;

            if (userRoles.Contains("admin"))
            {
                // Admin can handle ALL pending requests
                pending = await _service.GetAllPendingRequestsAsync();
            }
            else
            {
                // Instructor gets only requests relevant to their assigned courses
                pending = await _service.GetPendingRequestsForInstructorAsync(username);
            }

            return Ok(pending);

        }

    }
}
