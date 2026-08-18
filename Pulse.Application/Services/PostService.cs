using Pulse.Application.Common;
using Pulse.Application.DTOs.Post;
using Pulse.Application.Interfaces;
using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUploadService _uploadService;
        private readonly INotificationRepository _notificationRepository;
        public PostService(
            IPostRepository postRepository,
            IUserRepository userRepository,
            IUploadService uploadService,
            INotificationRepository notificationRepository)
        {
            _postRepository = postRepository;
            _userRepository = userRepository;
            _uploadService = uploadService;
            _notificationRepository = notificationRepository;
        }

        public async Task<ApiResponse<PostResponse>> CreatePostAsync(Guid userId, CreatePostRequest request)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                return ApiResponse<PostResponse>.FailureResponse("User not found.");
            }
            //var imageUrl = await _uploadService.UploadImageAsync(request.Image);
            var post = new Post
            {
                UserId = userId,
                Caption = request.Caption,
                ImageUrl = request.ImageUrl,
                Location = request.Location
            };

            await _postRepository.AddAsync(post);
            await _postRepository.SaveChangesAsync();

            var response = new PostResponse
            {
                Id = post.Id,
                UserId = user.Id,
                Username = user.Username,
                Caption = post.Caption,
                ImageUrl = post.ImageUrl,
                Location = post.Location,
                CreatedAt = post.CreatedAt
            };

            return ApiResponse<PostResponse>.SuccessResponse(
                response,
                "Post created successfully.");
        }

        public async Task<ApiResponse<List<PostResponse>>> GetMyPostsAsync(Guid userId)
        {
            var posts = await _postRepository.GetMyPostsAsync(userId);

            var result = posts.Select(x => new PostResponse
            {
                Id = x.Id,
                UserId = x.UserId,
                Username = x.User.Username,
                Caption = x.Caption,
                ImageUrl = x.ImageUrl,
                Location = x.Location,
                CreatedAt = x.CreatedAt
            }).ToList();

            return ApiResponse<List<PostResponse>>
                .SuccessResponse(result, "Posts fetched successfully.");
        }
        public async Task<ApiResponse<List<PostResponse>>> GetUserPostsAsync(Guid userId)
        {
            var posts = await _postRepository.GetUserPostsAsync(userId);

            var result = posts.Select(x => new PostResponse
            {
                Id = x.Id,
                UserId = x.UserId,
                Username = x.User.Username,
                Caption = x.Caption,
                ImageUrl = x.ImageUrl,
                Location = x.Location,
                CreatedAt = x.CreatedAt
            }).ToList();

            return ApiResponse<List<PostResponse>>
                .SuccessResponse(result, "Posts fetched successfully.");
        }
        public async Task<ApiResponse<PostResponse>> GetPostByIdAsync(Guid id)
        {
            var post = await _postRepository.GetByIdAsync(id);

            if (post == null)
            {
                return ApiResponse<PostResponse>.FailureResponse("Post not found.");
            }

            var result = new PostResponse
            {
                Id = post.Id,
                UserId = post.UserId,
                Username = post.User.Username,
                Caption = post.Caption,
                ImageUrl = post.ImageUrl,
                Location = post.Location,
                CreatedAt = post.CreatedAt
            };

            return ApiResponse<PostResponse>.SuccessResponse(result, "Post fetched successfully.");
        }
        public async Task<ApiResponse<PostResponse>> UpdatePostAsync(Guid userId, Guid postId, UpdatePostRequest request)
        {
            var post = await _postRepository.GetByIdAsync(postId);

            if (post == null)
                return ApiResponse<PostResponse>.FailureResponse("Post not found.");

            if (post.UserId != userId)
                return ApiResponse<PostResponse>.FailureResponse("You can update only your own post.");

            post.Caption = request.Caption;
            post.ImageUrl = request.ImageUrl;
            post.Location = request.Location;
            post.UpdatedAt = DateTime.UtcNow;

            await _postRepository.SaveChangesAsync();

            var result = new PostResponse
            {
                Id = post.Id,
                UserId = post.UserId,
                Username = post.User.Username,
                Caption = post.Caption,
                ImageUrl = post.ImageUrl,
                Location = post.Location,
                CreatedAt = post.CreatedAt
            };

            return ApiResponse<PostResponse>.SuccessResponse(result, "Post updated successfully.");
        }
        public async Task<ApiResponse<string>> DeletePostAsync(Guid userId, Guid postId)
        {
            var post = await _postRepository.GetByIdAsync(postId);

            if (post == null)
                return ApiResponse<string>.FailureResponse("Post not found.");

            if (post.UserId != userId)
                return ApiResponse<string>.FailureResponse("You can delete only your own post.");
            await _notificationRepository.DeleteByPostIdAsync(postId);

            await _postRepository.DeleteAsync(post);

            await _postRepository.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse("Deleted", "Post deleted successfully.");
        }
        public async Task<ApiResponse<List<PostResponse>>> GetFeedAsync(Guid userId)
        {
            var posts = await _postRepository.GetFeedAsync(userId);

            var result = posts.Select(x => new PostResponse
            {
                Id = x.Id,
                UserId = x.UserId,
                Username = x.User.Username,
                Caption = x.Caption,
                ImageUrl = x.ImageUrl,
                Location = x.Location,
                CreatedAt = x.CreatedAt,

                LikesCount = x.Likes.Count,
                CommentsCount = x.Comments.Count,
                IsLiked = x.Likes.Any(l => l.UserId == userId)

            }).ToList();

            return ApiResponse<List<PostResponse>>
                .SuccessResponse(result, "Feed fetched successfully.");
        }
    }
}
