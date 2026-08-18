using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.DTOs.Story
{
    public class CreateStoryRequest
    {
        public string ImageUrl { get; set; } = string.Empty;

        public string? Caption { get; set; }
    }
}
