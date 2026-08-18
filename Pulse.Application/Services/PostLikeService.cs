using Pulse.Application.Common;
using Pulse.Application.DTOs.Likes;
using Pulse.Application.Interfaces;
using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Services
{
    public class PostLikeService : IPostLikeService
    {
        private readonly IPostLikeRepository _likeRepository;
        private readonly IPostRepository _postRepository;
        private readonly INotificationService _notificationService;

        public PostLikeService(
            IPostLikeRepository likeRepository,
            IPostRepository postRepository,
            INotificationService notificationService)
        {
            _likeRepository = likeRepository;
            _postRepository = postRepository;
            _notificationService = notificationService;
        }

        public async Task<ApiResponse<string>> LikePostAsync(Guid postId, Guid userId)
        {
            var post = await _postRepository.GetByIdAsync(postId);

            if (post == null)
                return ApiResponse<string>.FailureResponse("Post not found.");

            var existing = await _likeRepository.GetLikeAsync(postId, userId);

            if (existing != null)
                return ApiResponse<string>.FailureResponse("You already liked this post.");

            var like = new PostLike
            {
                PostId = postId,
                UserId = userId
            };

            await _likeRepository.AddAsync(like);
            await _likeRepository.SaveChangesAsync();
            await _notificationService.CreateNotificationAsync(
    post.UserId,
    userId,
    post.Id,
    "LIKE",
    "liked your post.");
            return ApiResponse<string>.SuccessResponse("", "Post liked successfully.");
        }

        public async Task<ApiResponse<string>> UnlikePostAsync(Guid postId, Guid userId)
        {
            var like = await _likeRepository.GetLikeAsync(postId, userId);

            if (like == null)
                return ApiResponse<string>.FailureResponse("Like not found.");

            await _likeRepository.RemoveAsync(like);
            await _likeRepository.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse("", "Post unliked successfully.");
        }

        public async Task<ApiResponse<LikeResponse>> GetLikesAsync(Guid postId, Guid userId)
        {
            var count = await _likeRepository.GetLikesCountAsync(postId);

            var isLiked = await _likeRepository.IsLikedAsync(postId, userId);

            return ApiResponse<LikeResponse>.SuccessResponse(
                new LikeResponse
                {
                    LikesCount = count,
                    IsLiked = isLiked
                },
                "Likes fetched successfully.");
        }
    }
}
