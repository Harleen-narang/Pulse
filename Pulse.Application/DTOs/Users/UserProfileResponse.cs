using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.DTOs.Users
{
    public class UserProfileResponse
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Bio { get; set; }

        public string? ProfileImageUrl { get; set; }

        public string? CoverImageUrl { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string? Gender { get; set; }

        public bool IsVerified { get; set; }

        public bool IsPrivate { get; set; }

        public bool IsActive { get; set; }

        public DateTime? LastSeen { get; set; }
        public int PostsCount { get; set; }

        public int FollowersCount { get; set; }

        public int FollowingCount { get; set; }

        public bool IsFollowing { get; set; }
    }
}
