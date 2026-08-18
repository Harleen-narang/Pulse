using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Pulse.API.Hubs;
using Pulse.Application.DTOs.Chats;
using Pulse.Application.Interfaces;
using System.Security.Claims;

namespace Pulse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly IHubContext<ChatHub> _hubContext;
        public ChatController(IChatService chatService, IHubContext<ChatHub> hubContext)
        {
            _chatService = chatService;
            _hubContext = hubContext;
        }

        [HttpPost("conversation")]
        public async Task<IActionResult> CreateConversation(CreateConversationRequest request)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _chatService.CreateConversationAsync(userId, request.UserId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("conversations")]
        public async Task<IActionResult> GetMyConversations()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _chatService.GetMyConversationsAsync(userId);

            return Ok(result);
        }

        [HttpPost("message")]
        public async Task<IActionResult> SendMessage(SendMessageRequest request)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _chatService.SendMessageAsync(userId, request);

            if (!result.Success)
                return BadRequest(result);
            await _hubContext.Clients
    .Group(request.ConversationId.ToString())
    .SendAsync("ReceiveMessage", result.Data);

            return Ok(result);

        }

        [HttpGet("messages/{conversationId}")]
        public async Task<IActionResult> GetMessages(Guid conversationId)
        {
            var result = await _chatService.GetMessagesAsync(conversationId);

            return Ok(result);
        }
        [HttpPut("seen/{conversationId}")]
        public async Task<IActionResult> MarkSeen(Guid conversationId)
        {
            var userId = Guid.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            await _chatService.MarkConversationSeenAsync(
                conversationId,
                userId);

            return Ok();
        }
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = Guid.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result =
                await _chatService.GetUnreadConversationCountAsync(userId);

            return Ok(result);
        }
    }
}
