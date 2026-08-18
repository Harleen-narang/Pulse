using Pulse.Application.Common;
using Pulse.Application.DTOs.Chats;
using Pulse.Application.Interfaces;
using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Services
{
    public class ChatService : IChatService
    {
        private readonly IConversationRepository _conversationRepository;
        private readonly IMessageRepository _messageRepository;
        private readonly IUserRepository _userRepository;


        public ChatService(
            IConversationRepository conversationRepository,
            IMessageRepository messageRepository,
            IUserRepository userRepository)
        {
            _conversationRepository = conversationRepository;
            _messageRepository = messageRepository;
            _userRepository = userRepository;
        }
        public async Task<ApiResponse<Guid>> CreateConversationAsync(Guid currentUserId, Guid otherUserId)
        {
            if (currentUserId == otherUserId)
            {
                return ApiResponse<Guid>.FailureResponse("You cannot chat with yourself.");
            }

            var existing = await _conversationRepository
                .GetConversationBetweenUsersAsync(currentUserId, otherUserId);

            if (existing != null)
            {
                return ApiResponse<Guid>.SuccessResponse(
                    existing.Id,
                    "Conversation already exists.");
            }

            var conversation = new Conversation();

            conversation.Participants.Add(new ConversationParticipant
            {
                UserId = currentUserId
            });

            conversation.Participants.Add(new ConversationParticipant
            {
                UserId = otherUserId
            });

            await _conversationRepository.AddAsync(conversation);

            await _conversationRepository.SaveChangesAsync();

            return ApiResponse<Guid>.SuccessResponse(
                conversation.Id,
                "Conversation created successfully.");
        }

        public async Task<ApiResponse<List<MessageResponse>>> GetMessagesAsync(Guid conversationId)
        {
            var messages =
                await _messageRepository.GetConversationMessagesAsync(conversationId);

            var result = messages.Select(x => new MessageResponse
            {
                Id = x.Id,
                SenderId = x.SenderId,
                SenderUsername = x.Sender.Username,
                Content = x.Content,
                IsRead = x.IsRead,
                SeenAt = x.SeenAt,
                CreatedAt = x.CreatedAt
            }).ToList();

            return ApiResponse<List<MessageResponse>>
                .SuccessResponse(result, "Messages fetched successfully.");
        }
        //public async Task<ApiResponse<List<ConversationResponse>>> GetMyConversationsAsync(Guid userId)
        //{
        //    var conversations =
        //        await _conversationRepository.GetUserConversationsAsync(userId);

        //    var result = conversations.Select(c =>
        //    {
        //        var other = c.Participants
        //            .First(x => x.UserId != userId)
        //            .User;

        //        var lastMessage = c.Messages
        //            .OrderByDescending(x => x.CreatedAt)
        //            .FirstOrDefault();

        //        return new ConversationResponse
        //        {
        //            ConversationId = c.Id,
        //            UserId = other.Id,
        //            Username = other.Username,
        //            ProfileImageUrl = other.ProfileImageUrl,
        //            LastMessage = lastMessage?.Content,
        //            LastMessageAt = lastMessage?.CreatedAt
        //        };
        //    }).ToList();

        //    return ApiResponse<List<ConversationResponse>>
        //        .SuccessResponse(result, "Conversations fetched successfully.");
        //}
        public async Task<ApiResponse<List<ConversationResponse>>> GetMyConversationsAsync(Guid userId)
        {
            var conversations =
                await _conversationRepository.GetUserConversationsAsync(userId);

            var result = conversations.Select(c =>
            {
                var other = c.Participants
                    .First(x => x.UserId != userId)
                    .User;

                var lastMessage = c.Messages
                    .OrderByDescending(x => x.CreatedAt)
                    .FirstOrDefault();

                var unreadCount = c.Messages.Count(x =>
                    !x.IsRead &&
                    x.SenderId != userId);

                return new ConversationResponse
                {
                    ConversationId = c.Id,
                    UserId = other.Id,
                    Username = other.Username,
                    ProfileImageUrl = other.ProfileImageUrl,
                    LastMessage = lastMessage?.Content,
                    LastMessageAt = lastMessage?.CreatedAt,

                    UnreadCount = unreadCount,
                    HasUnread = unreadCount > 0
                };
            }).ToList();

            return ApiResponse<List<ConversationResponse>>
                .SuccessResponse(result, "Conversations fetched successfully.");
        }
        public async Task<ApiResponse<MessageResponse>> SendMessageAsync(
    Guid senderId,
    SendMessageRequest request)
        {
            var conversation =
                await _conversationRepository.GetByIdAsync(request.ConversationId);

            if (conversation == null)
            {
                return ApiResponse<MessageResponse>
                    .FailureResponse("Conversation not found.");
            }

            var sender = await _userRepository.GetByIdAsync(senderId);
            if (!conversation.Participants.Any(x => x.UserId == senderId))
            {
                return ApiResponse<MessageResponse>
                    .FailureResponse("You are not a participant of this conversation.");
            }
            var message = new Message
            {
                ConversationId = request.ConversationId,
                SenderId = senderId,
                Content = request.Content,
                IsRead = false
            };

            await _messageRepository.AddAsync(message);

            await _messageRepository.SaveChangesAsync();

            return ApiResponse<MessageResponse>.SuccessResponse(
                new MessageResponse
                {
                    Id = message.Id,
                    SenderId = senderId,
                    SenderUsername = sender!.Username,
                    Content = message.Content,
                    IsRead = false,
                    CreatedAt = message.CreatedAt
                },
                "Message sent successfully.");
        }
        public async Task<ApiResponse<string>> MarkConversationSeenAsync(
    Guid conversationId,
    Guid currentUserId)
        {
            await _messageRepository.MarkAsSeenAsync(
                conversationId,
                currentUserId);

            return ApiResponse<string>.SuccessResponse(
                "",
                "Messages marked as seen.");
        }
        public async Task<ApiResponse<int>> GetUnreadConversationCountAsync(Guid currentUserId)
        {
            var count = await _messageRepository
                .GetUnreadConversationCountAsync(currentUserId);

            return ApiResponse<int>.SuccessResponse(
                count,
                "Unread chat count");
        }
    }
}
