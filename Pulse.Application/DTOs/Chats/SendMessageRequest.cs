using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.DTOs.Chats
{
    public class SendMessageRequest
    {
        public Guid ConversationId { get; set; }

        public string Content { get; set; } = string.Empty;
    }
}
