using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pulse.Application.Interfaces;
using System.Security.Claims;

namespace Pulse.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class FollowController : ControllerBase
    {
        private readonly IFollowService _followService;

        public FollowController(IFollowService followService)
        {
            _followService = followService;
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> Follow(Guid userId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized();

            var followerId = Guid.Parse(userIdClaim.Value);

            var result = await _followService.FollowUserAsync(followerId, userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpDelete("{userId}")]
        public async Task<IActionResult> Unfollow(Guid userId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized();

            var followerId = Guid.Parse(userIdClaim.Value);

            var result = await _followService.UnfollowUserAsync(followerId, userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpGet("followers/{userId}")]
        public async Task<IActionResult> GetFollowers(Guid userId)
        {
            var result = await _followService.GetFollowersAsync(userId);

            return Ok(result);
        }
        [HttpGet("following/{userId}")]
        public async Task<IActionResult> GetFollowing(Guid userId)
        {
            var result = await _followService.GetFollowingAsync(userId);

            return Ok(result);
        }
        [HttpGet("is-following/{userId}")]
        public async Task<IActionResult> IsFollowing(Guid userId)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized();

            var currentUserId = Guid.Parse(userIdClaim.Value);

            var result = await _followService.IsFollowingAsync(currentUserId, userId);

            return Ok(result);
        }
        [HttpGet("count/{userId}")]
        public async Task<IActionResult> GetCount(Guid userId)
        {
            var result = await _followService.GetFollowCountAsync(userId);

            return Ok(result);
        }
    }
}
