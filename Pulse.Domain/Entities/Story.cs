using Pulse.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Domain.Entities
{
    public class Story : BaseEntity
    {
        public Guid UserId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string? Caption { get; set; }

        public DateTime ExpiresAt { get; set; }

        public User User { get; set; } = null!;

        public ICollection<StoryView> Views { get; set; }
            = new List<StoryView>();
    }
}
