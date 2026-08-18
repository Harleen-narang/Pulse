using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pulse.Application.DTOs.Comments;
using Pulse.Application.Interfaces;
using System.Security.Claims;

namespace Pulse.API.Controllers
{
    [ApiController]
    [Route("api/posts")]
    [Authorize]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost("{postId}/comments")]
        public async Task<IActionResult> AddComment(
            Guid postId,
            AddCommentRequest request)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _commentService.AddCommentAsync(
                postId,
                userId,
                request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("{postId}/comments")]
        public async Task<IActionResult> GetComments(Guid postId)
        {
            var result = await _commentService.GetCommentsAsync(postId);

            return Ok(result);
        }

        [HttpDelete("comments/{commentId}")]
        public async Task<IActionResult> DeleteComment(Guid commentId)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _commentService.DeleteCommentAsync(
                commentId,
                userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
