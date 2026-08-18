using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pulse.Application.DTOs.Story;
using Pulse.Application.Interfaces;
using System.Security.Claims;

namespace Pulse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StoryController : ControllerBase
    {
        private readonly IStoryService _storyService;

        public StoryController(IStoryService storyService)
        {
            _storyService = storyService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateStory(CreateStoryRequest request)
        {
            var userId = Guid.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _storyService.CreateStoryAsync(
                userId,
                request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("feed")]
        public async Task<IActionResult> Feed()
        {
            var userId = Guid.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _storyService.GetFeedStoriesAsync(userId);

            return Ok(result);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> UserStories(Guid userId)
        {
            var currentUserId = Guid.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _storyService.GetUserStoriesAsync(
                userId,
                currentUserId);

            return Ok(result);
        }

        [HttpPost("view/{storyId}")]
        public async Task<IActionResult> ViewStory(Guid storyId)
        {
            var userId = Guid.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _storyService.ViewStoryAsync(
                storyId,
                userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{storyId}")]
        public async Task<IActionResult> DeleteStory(Guid storyId)
        {
            var userId = Guid.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _storyService.DeleteStoryAsync(
                storyId,
                userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("viewers/{storyId}")]
        public async Task<IActionResult> Viewers(Guid storyId)
        {
            var userId = Guid.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _storyService.GetStoryViewersAsync(
                storyId,
                userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
