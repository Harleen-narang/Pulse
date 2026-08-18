using Pulse.Application.Common;
using Pulse.Application.DTOs.Follow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IFollowService
    {
        Task<ApiResponse<string>> FollowUserAsync(Guid followerId, Guid followingId);

        Task<ApiResponse<string>> UnfollowUserAsync(Guid followerId, Guid followingId);
        Task<ApiResponse<List<FollowerResponse>>> GetFollowersAsync(Guid userId);

        Task<ApiResponse<List<FollowerResponse>>> GetFollowingAsync(Guid userId);

        Task<ApiResponse<bool>> IsFollowingAsync(Guid followerId, Guid followingId);

        Task<ApiResponse<FollowCountResponse>> GetFollowCountAsync(Guid userId);

    }
}
