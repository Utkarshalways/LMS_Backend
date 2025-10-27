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

    }
}
