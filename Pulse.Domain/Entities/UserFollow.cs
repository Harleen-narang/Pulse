using Pulse.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Domain.Entities
{
    public class UserFollow : BaseEntity
    {
        public Guid FollowerId { get; set; }

        public Guid FollowingId { get; set; }

        public DateTime FollowedOn { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public User Follower { get; set; } = null!;

        public User Following { get; set; } = null!;
    }
}
