using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.AspNetCore.Mvc;
using System.Security.AccessControl;

namespace AuthCheck.Controllers
{
    [ApiController]
    [Route("api")]
    public class CourseProgressController : ControllerBase
    {
        private readonly ICourseProgressService service;

        public CourseProgressController(ICourseProgressService service)
        {
            this.service = service;
        }

        [HttpGet("user/{userId}/course/{courseId}")]
        public async Task<ActionResult<CourseProgressDto>> GetUserCourseProgress(Guid userId, long courseId)
        {
            var progress = await service.GetProgressForUserCourseAsync(userId, courseId);
            return progress == null ? NotFound() : Ok(progress);
        }

        [HttpGet("course/{courseId}/all-users")]
        public async Task<ActionResult<List<CourseProgressDto>>> GetCourseProgressForAllUsers(long courseId)
        {
            var allProgress = await service.GetProgressForCourseAllUsersAsync(courseId);
            return Ok(allProgress);
        }

        [HttpGet("user/{userId}/all")]
        public async Task<ActionResult<List<CourseProgressDto>>> GetAllProgressForUser(Guid userId)
        {
            var allUserProgress = await service.GetAllProgressForUserAsync(userId);
            return Ok(allUserProgress);
        }
    }


}

