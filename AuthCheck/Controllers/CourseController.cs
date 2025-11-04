using AuthCheck.Interfaces;
using AuthCheck.Model;
using AuthCheck.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AuthCheck.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;

        public CoursesController(ICourseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _service.GetAllCoursesAsync();
            return Ok(courses); // List<CourseReadDto>
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var result = await _service.GetCourseByIdAsync(id); 
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "admin,instructor")] 
        public async Task<IActionResult> Create([FromBody] CourseCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var username = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value;
            Console.WriteLine(username);
            if (username == null)
                return Unauthorized();

            var created = await _service.CreateCourseAsync(dto, username);
            return CreatedAtAction(nameof(Get), new { id = created.CourseId }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> Update(long id, [FromBody] CourseUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (id != dto.CourseId) return BadRequest();

            var updated = await _service.UpdateCourseAsync(dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> Delete(long id)
        {
            var success = await _service.DeleteCourseAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpGet("{courseId}/progress")]
        [Authorize]
        public async Task<IActionResult> GetUserProgress(long courseId, [FromQuery] Guid userId)
        {
            if (userId == Guid.Empty)
                return BadRequest(new { error = "UserId must be provided and valid GUID." });

            double percent = await _service.GetUserCourseProgressPercent(courseId, userId);
            return Ok(new { CourseId = courseId, UserId = userId, Progress = percent });
        }

        [HttpGet("filtered")]
        public async Task<ActionResult<List<CourseReadDto>>> GetFilteredCourses([FromQuery] string? search)
        {
            var courses = await _service.GetCoursesFiltered(search);
            return Ok(courses);
        }

    }
}
