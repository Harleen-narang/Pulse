using Pulse.Application.Common;
using Pulse.Application.DTOs.Post;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IPostService
    {
        Task<ApiResponse<PostResponse>> CreatePostAsync(Guid userId, CreatePostRequest request);
        Task<ApiResponse<List<PostResponse>>> GetMyPostsAsync(Guid userId);

        Task<ApiResponse<List<PostResponse>>> GetUserPostsAsync(Guid userId);

        Task<ApiResponse<PostResponse>> GetPostByIdAsync(Guid id);

        Task<ApiResponse<PostResponse>> UpdatePostAsync(Guid userId, Guid postId, UpdatePostRequest request);

        Task<ApiResponse<string>> DeletePostAsync(Guid userId, Guid postId);
        Task<ApiResponse<List<PostResponse>>> GetFeedAsync(Guid userId);
    }
}
