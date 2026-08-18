using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.DTOs.Story
{
    public class StoryFeedResponse
    {
        public Guid UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string? ProfileImageUrl { get; set; }

        public bool HasUnViewedStory { get; set; }

        public StoryResponse? LatestStory { get; set; }
    }
}
