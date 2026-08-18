using Pulse.Application.Common;
using Pulse.Application.DTOs.Comments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface ICommentService
    {
        Task<ApiResponse<CommentResponse>> AddCommentAsync(
            Guid postId,
            Guid userId,
            AddCommentRequest request);

        Task<ApiResponse<List<CommentResponse>>> GetCommentsAsync(Guid postId);

        Task<ApiResponse<string>> DeleteCommentAsync(
            Guid commentId,
            Guid userId);
    }
}
