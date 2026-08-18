using Pulse.Application.Common;
using Pulse.Application.DTOs.Notifications;
using Pulse.Application.Interfaces;
using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task CreateNotificationAsync(
            Guid userId,
            Guid senderId,
            Guid? postId,
            string type,
            string message)
        {
            if (userId == senderId)
                return;

            var notification = new Notification
            {
                UserId = userId,
                SenderId = senderId,
                PostId = postId,
                Type = type,
                Message = message,
                IsRead = false
            };

            await _notificationRepository.AddAsync(notification);
            await _notificationRepository.SaveChangesAsync();
        }

        public async Task<ApiResponse<List<NotificationResponse>>> GetNotificationsAsync(Guid userId)
        {
            var notifications = await _notificationRepository.GetUserNotificationsAsync(userId);

            var result = notifications.Select(x => new NotificationResponse
            {
                Id = x.Id,
                SenderId = x.SenderId,
                SenderUsername = x.Sender.Username,
                SenderProfileImageUrl = x.Sender.ProfileImageUrl,
                PostId = x.PostId,
                Type = x.Type,
                Message = x.Message,
                IsRead = x.IsRead,
                CreatedAt = x.CreatedAt
            }).ToList();

            return ApiResponse<List<NotificationResponse>>
                .SuccessResponse(result, "Notifications fetched successfully.");
        }

        public async Task<ApiResponse<string>> MarkAsReadAsync(Guid notificationId, Guid userId)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId);

            if (notification == null)
                return ApiResponse<string>.FailureResponse("Notification not found.");

            if (notification.UserId != userId)
                return ApiResponse<string>.FailureResponse("Unauthorized.");

            notification.IsRead = true;

            await _notificationRepository.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse("", "Notification marked as read.");
        }

        public async Task<ApiResponse<string>> MarkAllAsReadAsync(Guid userId)
        {
            await _notificationRepository.MarkAllAsReadAsync(userId);

            await _notificationRepository.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse("", "All notifications marked as read.");
        }

        public async Task<ApiResponse<int>> GetUnreadCountAsync(Guid userId)
        {
            var count = await _notificationRepository.GetUnreadCountAsync(userId);

            return ApiResponse<int>.SuccessResponse(
                count,
                "Unread count fetched successfully.");
        }
    }
}
