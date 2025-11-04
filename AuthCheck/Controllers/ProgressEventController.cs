using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.AspNetCore.Mvc;

namespace AuthCheck.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProgressEventController : ControllerBase
    {
        private readonly IProgressEventService service;

        public ProgressEventController(IProgressEventService service)
        {
            this.service = service;
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<ProgressEventDto>>> GetEventsForUser(Guid userId)
        {
            var events = await service.GetEventsForUserAsync(userId);
            return Ok(events);
        }

        [HttpGet("course/{courseId}")]
        public async Task<ActionResult<List<ProgressEventDto>>> GetEventsForCourse(long courseId)
        {
            var events = await service.GetEventsForCourseAsync(courseId);
            return Ok(events);
        }

        [HttpGet("course/{courseId}/all-users")]
        public async Task<ActionResult<List<ProgressEventDto>>> GetEventsForCourseAllUsers(long courseId)
        {
            var events = await service.GetEventsForCourseAllUsersAsync(courseId);
            return Ok(events);
        }

        [HttpGet("module/{moduleId}/user/{userId}")]
        public async Task<ActionResult<List<ProgressEventDto>>> GetEventsForModule(long moduleId, Guid userId)
        {
            var events = await service.GetEventsForModuleAsync(moduleId, userId);
            return Ok(events);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProgressEvent([FromBody] ProgressEventDto dto)
        {
            await service.CreateProgressEventAsync(dto);
            return Ok();
        }
    }
}
