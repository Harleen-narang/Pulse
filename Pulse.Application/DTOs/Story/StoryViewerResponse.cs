using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.DTOs.Story
{
    public class StoryViewerResponse
    {
        public Guid ViewerId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string? ProfileImageUrl { get; set; }

        public DateTime ViewedAt { get; set; }
    }
}
