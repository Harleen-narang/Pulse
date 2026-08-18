using Pulse.Application.Common;
using Pulse.Application.DTOs.Comments;
using Pulse.Application.Interfaces;
using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IPostRepository _postRepository;
        private readonly INotificationService _notificationService;

        public CommentService(
            ICommentRepository commentRepository,
            IPostRepository postRepository,
            INotificationService notificationService)
        {
            _commentRepository = commentRepository;
            _postRepository = postRepository;
            _notificationService = notificationService;
        }

        public async Task<ApiResponse<CommentResponse>> AddCommentAsync(
            Guid postId,
            Guid userId,
            AddCommentRequest request)
        {
            var post = await _postRepository.GetByIdAsync(postId);

            if (post == null)
            {
                return ApiResponse<CommentResponse>
                    .FailureResponse("Post not found.");
            }

            var comment = new Comment
            {
                PostId = postId,
                UserId = userId,
                Content = request.Content,
                ParentCommentId = request.ParentCommentId
            };

            await _commentRepository.AddAsync(comment);
            await _commentRepository.SaveChangesAsync();
            await _notificationService.CreateNotificationAsync(
    post.UserId,
    userId,
    post.Id,
    "COMMENT",
    "commented on your post.");

            // Load the saved comment with User navigation property
            comment = await _commentRepository.GetByIdAsync(comment.Id);

            var response = new CommentResponse
            {
                Id = comment!.Id,
                UserId = comment.UserId,
                Username = comment.User.Username,
                ProfileImageUrl = comment.User.ProfileImageUrl,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt
            };

            return ApiResponse<CommentResponse>.SuccessResponse(
                response,
                "Comment added successfully.");
        }

        public async Task<ApiResponse<List<CommentResponse>>> GetCommentsAsync(Guid postId)
        {
            var comments = await _commentRepository.GetCommentsAsync(postId);

            var dictionary = comments.ToDictionary(
                x => x.Id,
                x => new CommentResponse
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    Username = x.User.Username,
                    ProfileImageUrl = x.User.ProfileImageUrl,
                    Content = x.Content,
                    CreatedAt = x.CreatedAt,
                    ParentCommentId = x.ParentCommentId
                });

            foreach (var comment in comments)
            {
                if (comment.ParentCommentId.HasValue)
                {
                    if (dictionary.TryGetValue(comment.ParentCommentId.Value, out var parent))
                    {
                        parent.Replies.Add(dictionary[comment.Id]);
                    }
                }
            }

            var rootComments = dictionary.Values
                .Where(x => x.ParentCommentId == null)
                .OrderBy(x => x.CreatedAt)
                .ToList();

            return ApiResponse<List<CommentResponse>>
                .SuccessResponse(rootComments, "Comments fetched successfully.");
        }

        public async Task<ApiResponse<string>> DeleteCommentAsync(
            Guid commentId,
            Guid userId)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);

            if (comment == null)
            {
                return ApiResponse<string>
                    .FailureResponse("Comment not found.");
            }

            if (comment.UserId != userId)
            {
                return ApiResponse<string>
                    .FailureResponse("You can delete only your own comment.");
            }

            await _commentRepository.RemoveAsync(comment);
            await _commentRepository.SaveChangesAsync();

            return ApiResponse<string>
                .SuccessResponse("", "Comment deleted successfully.");
        }
    }
}
