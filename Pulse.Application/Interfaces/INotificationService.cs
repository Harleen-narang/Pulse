using Pulse.Application.Common;
using Pulse.Application.DTOs.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(
            Guid userId,
            Guid senderId,
            Guid? postId,
            string type,
            string message);

        Task<ApiResponse<List<NotificationResponse>>> GetNotificationsAsync(Guid userId);

        Task<ApiResponse<string>> MarkAsReadAsync(Guid notificationId, Guid userId);

        Task<ApiResponse<string>> MarkAllAsReadAsync(Guid userId);

        Task<ApiResponse<int>> GetUnreadCountAsync(Guid userId);
    }
}
