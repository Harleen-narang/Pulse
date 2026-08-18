using Pulse.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Domain.Entities
{
    public class ConversationParticipant : BaseEntity
    {
        public Guid ConversationId { get; set; }

        public Guid UserId { get; set; }

        public Conversation Conversation { get; set; } = null!;

        public User User { get; set; } = null!;
    }
}
