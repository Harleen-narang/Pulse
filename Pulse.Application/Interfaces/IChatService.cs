using Pulse.Application.Common;
using Pulse.Application.DTOs.Chats;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IChatService
    {
        Task<ApiResponse<Guid>> CreateConversationAsync(Guid currentUserId, Guid otherUserId);

        Task<ApiResponse<List<ConversationResponse>>> GetMyConversationsAsync(Guid userId);

        Task<ApiResponse<MessageResponse>> SendMessageAsync(Guid senderId, SendMessageRequest request);

        Task<ApiResponse<List<MessageResponse>>> GetMessagesAsync(Guid conversationId);
        Task<ApiResponse<string>> MarkConversationSeenAsync(
    Guid conversationId,
    Guid currentUserId);
        Task<ApiResponse<int>> GetUnreadConversationCountAsync(Guid currentUserId);
    }
}
