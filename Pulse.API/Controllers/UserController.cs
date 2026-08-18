using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pulse.Application.DTOs.Users;
using Pulse.Application.Interfaces;
using System.Security.Claims;

namespace Pulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            Guid userId = Guid.Parse(userIdClaim.Value);

            var result = await _userService.GetMyProfileAsync(userId);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized();

            Guid userId = Guid.Parse(userIdClaim.Value);

            var result = await _userService.UpdateProfileAsync(userId, request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchUsers([FromQuery] string keyword)
        {
            var result = await _userService.SearchUsersAsync(keyword);

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserProfile(Guid id)
        {
            var result = await _userService.GetUserProfileAsync(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }

}
