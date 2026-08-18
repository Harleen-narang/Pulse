using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.DTOs.Post
{
    public class CreatePostRequest
    {
        public string Caption { get; set; } = string.Empty;

        //public IFormFile Image { get; set; } = null!;
        public string? ImageUrl { get; set; }

        public string? Location { get; set; }
    }
}
