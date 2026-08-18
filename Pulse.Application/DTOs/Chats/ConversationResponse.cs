using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.DTOs.Chats
{
    public class ConversationResponse
    {
        public Guid ConversationId { get; set; }

        public Guid UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string? ProfileImageUrl { get; set; }

        public string? LastMessage { get; set; }

        public DateTime? LastMessageAt { get; set; }
        public int UnreadCount { get; set; }

        public bool HasUnread { get; set; }
    }
}
