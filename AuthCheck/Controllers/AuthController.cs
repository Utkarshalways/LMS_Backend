using AuthCheck.Entities;
using AuthCheck.Model;
using AuthCheck.Services;
using AuthCheck.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace AuthCheck.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService service;

        public AuthController(IAuthService service)
        {
            this.service = service;
        }


        [HttpPost("register")]
        public async Task<ActionResult<User?>> Register(UserDto userDto)
        {
            var user = await service.RegisterAsync(userDto);
            if (user is null)
            {
                return BadRequest("Username already exists!!");
            }

            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login(UserDto userDto)
        {

            var user = await service.LoginAsync(userDto);

            if (user is null)
            {
                return BadRequest("Username or password is wrong");
            }
            return Ok(user);

        }


        [HttpGet("all-users")]
        [Authorize(Roles = "admin")] 
        public async Task<IActionResult> GetUsers()
        {
            var users = await service.GetAllUsers();
            return Ok(users);
        }


        [HttpPost("users/{userId}/make-instructor")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> MakeUserInstructor(Guid userId)
        {
            bool success = await service.MakeUserInstructorAsync(userId);
            if (success)
            {
                return Ok("User upgraded to instructor successfully.");
            }
            else
            {
                return BadRequest("Failed to upgrade user (user not found, already instructor, or role missing).");
            }
        }

        [HttpPut("convert-to-student/{userId}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> ConvertInstructorToStudent(Guid userId)
        {
            var success = await service.ConvertInstructorToStudentAsync(userId);
            if (!success) return NotFound("User not instructor or roles missing.");
            return Ok("User converted to student.");
        }

        [HttpGet("validate")]
        [Authorize]
        public IActionResult ValidateToken()
        {
            return Ok(new { valid = true });
        }

        [HttpGet("/api/account/me")]
        [Authorize]
        public async Task<ActionResult<UserProfileDto>> GetMe()
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(username)) 
                return Unauthorized();

            var user = await service.GetUserByUsernameAsync(username);
            if (user == null)
                return NotFound("User not found.");

            var roles = await service.GetUserRolesAsync(user.UserId);

            var profile = new UserProfileDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Roles = roles
            };
            return Ok(profile);
        }


        [HttpGet("users/{userId}/with-roles")]
        [Authorize(Roles = "admin,instructor")] // Or open for self info
        public async Task<IActionResult> GetUserWithRoles(Guid userId)
        {
            var user = await service.GetUserWithRolesAsync(userId);
            if (user == null) return NotFound();
            return Ok(user);
        }


        [HttpPost("googleAuth")]
        public async Task<ActionResult<string>> GoogleLogin([FromBody] GoogleLoginDto dto)
        {
            var token = await service.GoogleLoginAsync(dto.IdToken);
            if (string.IsNullOrEmpty(token))
                return BadRequest("Invalid Google token");
            return Ok(token);
        }

    }
}
