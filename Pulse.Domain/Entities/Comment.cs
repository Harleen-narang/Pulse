using Pulse.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Domain.Entities
{
    public class Comment : BaseEntity
    {
        public Guid PostId { get; set; }

        public Guid UserId { get; set; }

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
          public Guid? ParentCommentId { get; set; }

        public Post Post { get; set; } = null!;

        public User User { get; set; } = null!;
        public Comment? ParentComment { get; set; }

        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    }
}
