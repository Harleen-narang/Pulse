using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pulse.Application.Interfaces;
using System.Security.Claims;

namespace Pulse.API.Controllers
{
    [ApiController]
    [Route("api/posts")]
    [Authorize]
    public class PostLikesController : ControllerBase
    {
        private readonly IPostLikeService _likeService;

        public PostLikesController(IPostLikeService likeService)
        {
            _likeService = likeService;
        }

        [HttpPost("{postId}/like")]
        public async Task<IActionResult> Like(Guid postId)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _likeService.LikePostAsync(postId, userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{postId}/like")]
        public async Task<IActionResult> Unlike(Guid postId)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _likeService.UnlikePostAsync(postId, userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("{postId}/likes")]
        public async Task<IActionResult> GetLikes(Guid postId)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _likeService.GetLikesAsync(postId, userId);

            return Ok(result);
        }
    }
}
