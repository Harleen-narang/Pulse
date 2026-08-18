using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.DTOs.Likes
{
    public class LikeResponse
    {
        public int LikesCount { get; set; }

        public bool IsLiked { get; set; }
    }
}
