using Pulse.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public Guid UserId { get; set; }          // Receiver

        public Guid SenderId { get; set; }        // Who performed the action

        public Guid? PostId { get; set; }

        public string Type { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;

        public User Sender { get; set; } = null!;

        public Post? Post { get; set; }
    }
}
