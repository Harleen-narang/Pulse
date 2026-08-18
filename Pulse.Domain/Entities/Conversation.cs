using Pulse.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Domain.Entities
{
    public class Conversation : BaseEntity
    {
        public ICollection<ConversationParticipant> Participants { get; set; }
            = new List<ConversationParticipant>();

        public ICollection<Message> Messages { get; set; }
            = new List<Message>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
