using Pulse.Application.Common;
using Pulse.Application.DTOs.Likes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IPostLikeService
    {
        Task<ApiResponse<string>> LikePostAsync(Guid postId, Guid userId);

        Task<ApiResponse<string>> UnlikePostAsync(Guid postId, Guid userId);

        Task<ApiResponse<LikeResponse>> GetLikesAsync(Guid postId, Guid userId);
    }
}
