using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.DTOs.Post
{
    public class UpdatePostRequest
    {
        public string Caption { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public string? Location { get; set; }
    }
}
