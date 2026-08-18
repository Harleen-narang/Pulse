using Pulse.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Domain.Entities
{
    public class StoryView : BaseEntity
    {
        public Guid StoryId { get; set; }

        public Guid ViewerId { get; set; }

        public Story Story { get; set; } = null!;

        public User Viewer { get; set; } = null!;
    }
}
