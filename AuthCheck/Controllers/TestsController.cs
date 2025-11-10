using AuthCheck.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AuthCheck.Interfaces;

namespace AuthCheck.Controllers
{

    [ApiController]
    [Route("api/tests")]
    [Authorize] // Applies to all actions; you can also add [AllowAnonymous] to public endpoints if needed
    public class TestsController : ControllerBase
    {
        private readonly ITestService _service;

        public TestsController(ITestService service) => _service = service;

        [HttpPost("question")]
        [Authorize(Roles = "admin,instructor")] // Only instructors or admins can add questions
        public async Task<IActionResult> AddQuestion([FromBody] CreateQuestionDto q)
            => Ok(await _service.AddQuestionAsync(q));

        [HttpPost]
        [Authorize(Roles = "admin,instructor")] // Only instructors or admins can create tests
        public async Task<IActionResult> CreateTest([FromBody] CreateTestDto dto)
            => Ok(await _service.CreateTestAsync(dto));

        [HttpGet]
        [Authorize] // All authenticated users can view tests
        public async Task<IActionResult> GetTests()
            => Ok(await _service.GetTestsAsync());

        [HttpGet("{testId}")]
        [Authorize] // All authenticated users can view a specific test
        public async Task<IActionResult> GetTest(int testId)
        {
            var test = await _service.GetTestAsync(testId);
            if (test == null) return NotFound();
            return Ok(test);
        }

        [HttpGet("questions")]
        [Authorize] // All authenticated users can view questions
        public async Task<IActionResult> GetQuestions()
            => Ok(await _service.GetQuestionsAsync());

        [HttpPost("{testId}/attempt")]
        [Authorize(Roles = "student,admin,instructor")] 
        public async Task<IActionResult> AttemptTest(int testId, [FromBody] AttemptDto dto)
            => Ok(await _service.AttemptTestAsync(testId, dto));

        [HttpGet("{testId}/allattempts")]
        [Authorize(Roles = "admin,instructor,student")] // Only instructors or admins can view all attempts
        public async Task<IActionResult> GetTestAttempts(int testId)
            => Ok(await _service.GetTestAttemptsAsync(testId));


        [HttpDelete("{testId}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> DeleteTest(int testId)
        {
            var success = await _service.DeleteTestAsync(testId);
            if (!success) return NotFound();
            return NoContent();
        }

    }


}

