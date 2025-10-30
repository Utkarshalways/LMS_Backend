using AuthCheck.Interfaces;
using AuthCheck.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCheck.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService) => _userService = userService;

        [HttpPut("{id}/email")]
        [Authorize(Roles ="admin,instructor,student")]
        public async Task<IActionResult> UpdateEmail([FromBody] UserUpdateEmailDto dto)
        {
            var result = await _userService.UpdateEmailAsync(dto);
            return result ? Ok("Email updated.") : NotFound();
        }

        [HttpPut("{id}/username")]
        [Authorize(Roles = "admin,instructor,student")]
        public async Task<IActionResult> UpdateUsername([FromBody] UserUpdateUsernameDto dto)
        {
            var result = await _userService.UpdateUsernameAsync(dto);
            return result ? Ok("Username updated.") : NotFound();
        }

        [HttpPut("{id}/password")]
        [Authorize(Roles = "admin,instructor,student")]
        public async Task<IActionResult> ChangePassword([FromBody] UserChangePasswordDto dto)
        {
            var result = await _userService.ChangePasswordAsync(dto);
            return result ? Ok("Password changed.") : BadRequest("Invalid user or old password.");
        }
    }

}
