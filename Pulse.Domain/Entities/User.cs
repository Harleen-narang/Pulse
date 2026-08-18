using Pulse.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string? Bio { get; set; }

        public string? ProfileImageUrl { get; set; }

        public string? CoverImageUrl { get; set; }
        public DateTime DateOfBirth { get; set; }

        public string? Gender { get; set; }

        public bool IsVerified { get; set; } = false;

        public bool IsPrivate { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public DateTime LastLogin { get; set; }

        public DateTime? LastSeen { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

        public ICollection<UserFollow> Followers { get; set; } = new List<UserFollow>();

        public ICollection<UserFollow> Following { get; set; } = new List<UserFollow>();
        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<PostLike> Likes { get; set; } = new List<PostLike>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public ICollection<Notification> SentNotifications { get; set; } = new List<Notification>();
    }
}
