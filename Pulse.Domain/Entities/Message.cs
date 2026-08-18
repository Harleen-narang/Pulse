using Pulse.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Domain.Entities
{
    public class Message : BaseEntity
    {
        public Guid ConversationId { get; set; }

        public Guid SenderId { get; set; }

        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; }
        public DateTime? SeenAt { get; set; }
        public Conversation Conversation { get; set; } = null!;

        public User Sender { get; set; } = null!;
    }
}
