using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pulse.Application.DTOs.Post;
using Pulse.Application.Interfaces;
using System.Security.Claims;

namespace Pulse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost(CreatePostRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized();

            var userId = Guid.Parse(userIdClaim.Value);

            var result = await _postService.CreatePostAsync(userId, request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpGet("my-posts")]
        public async Task<IActionResult> GetMyPosts()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _postService.GetMyPostsAsync(userId);

            return Ok(result);
        }
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserPosts(Guid userId)
        {
            var result = await _postService.GetUserPostsAsync(userId);

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPost(Guid id)
        {
            var result = await _postService.GetPostByIdAsync(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdatePostRequest request)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _postService.UpdatePostAsync(userId, id, request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _postService.DeletePostAsync(userId, id);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpGet("feed")]
        public async Task<IActionResult> Feed()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _postService.GetFeedAsync(userId);

            return Ok(result);
        }
    }
}
