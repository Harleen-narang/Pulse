using Pulse.Application.Common;
using Pulse.Application.DTOs.Story;
using Pulse.Application.Interfaces;
using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Services
{
    public class StoryService : IStoryService
    {
        private readonly IStoryRepository _storyRepository;
        private readonly IUserRepository _userRepository;

        public StoryService(
            IStoryRepository storyRepository,
            IUserRepository userRepository)
        {
            _storyRepository = storyRepository;
            _userRepository = userRepository;
        }


        public async Task<ApiResponse<StoryResponse>> CreateStoryAsync(
    Guid currentUserId,
    CreateStoryRequest request)
        {
            var user = await _userRepository.GetByIdAsync(currentUserId);

            if (user == null)
                return ApiResponse<StoryResponse>.FailureResponse("User not found.");

            var story = new Story
            {
                UserId = currentUserId,
                ImageUrl = request.ImageUrl,
                Caption = request.Caption,
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            };

            await _storyRepository.AddAsync(story);

            await _storyRepository.SaveChangesAsync();

            return ApiResponse<StoryResponse>.SuccessResponse(
                new StoryResponse
                {
                    Id = story.Id,
                    UserId = currentUserId,
                    Username = user.Username,
                    ProfileImageUrl = user.ProfileImageUrl,
                    ImageUrl = story.ImageUrl,
                    Caption = story.Caption,
                    CreatedAt = story.CreatedAt,
                    ExpiresAt = story.ExpiresAt,
                    IsViewed = false,
                    ViewsCount = 0
                },
                "Story uploaded successfully.");
        }
        public async Task<ApiResponse<List<StoryFeedResponse>>> GetFeedStoriesAsync(
    Guid currentUserId)
        {
            var stories = await _storyRepository.GetFeedStoriesAsync(currentUserId);

            var result = stories
                .GroupBy(x => x.UserId)
                .Select(g =>
                {
                    var latest = g.OrderByDescending(x => x.CreatedAt).First();

                    return new StoryFeedResponse
                    {
                        UserId = latest.UserId,
                        Username = latest.User.Username,
                        ProfileImageUrl = latest.User.ProfileImageUrl,

                        HasUnViewedStory =
                            g.Any(s => !s.Views.Any(v => v.ViewerId == currentUserId)),

                        LatestStory = new StoryResponse
                        {
                            Id = latest.Id,
                            UserId = latest.UserId,
                            Username = latest.User.Username,
                            ProfileImageUrl = latest.User.ProfileImageUrl,
                            ImageUrl = latest.ImageUrl,
                            Caption = latest.Caption,
                            CreatedAt = latest.CreatedAt,
                            ExpiresAt = latest.ExpiresAt,
                            IsViewed = latest.Views.Any(v => v.ViewerId == currentUserId),
                            ViewsCount = latest.Views.Count
                        }
                    };
                })
                .ToList();

            return ApiResponse<List<StoryFeedResponse>>
                .SuccessResponse(result, "Stories fetched successfully.");
        }
        public async Task<ApiResponse<List<StoryResponse>>> GetUserStoriesAsync(
    Guid userId,
    Guid currentUserId)
        {
            var stories = await _storyRepository.GetUserStoriesAsync(userId);

            var result = stories.Select(x => new StoryResponse
            {
                Id = x.Id,
                UserId = x.UserId,
                Username = x.User.Username,
                ProfileImageUrl = x.User.ProfileImageUrl,
                ImageUrl = x.ImageUrl,
                Caption = x.Caption,
                CreatedAt = x.CreatedAt,
                ExpiresAt = x.ExpiresAt,
                IsViewed = x.Views.Any(v => v.ViewerId == currentUserId),
                ViewsCount = x.Views.Count
            }).ToList();

            return ApiResponse<List<StoryResponse>>
                .SuccessResponse(result, "Stories fetched successfully.");
        }
        public async Task<ApiResponse<string>> ViewStoryAsync(
    Guid storyId,
    Guid currentUserId)
        {
            var story = await _storyRepository.GetByIdAsync(storyId);

            if (story == null)
                return ApiResponse<string>.FailureResponse("Story not found.");

            await _storyRepository.AddViewAsync(new StoryView
            {
                StoryId = storyId,
                ViewerId = currentUserId
            });

            await _storyRepository.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse(
                "",
                "Story viewed.");
        }
        public async Task<ApiResponse<string>> DeleteStoryAsync(
    Guid storyId,
    Guid currentUserId)
        {
            var story = await _storyRepository.GetByIdAsync(storyId);

            if (story == null)
                return ApiResponse<string>.FailureResponse("Story not found.");

            if (story.UserId != currentUserId)
                return ApiResponse<string>.FailureResponse("Unauthorized.");

            await _storyRepository.RemoveAsync(story);

            await _storyRepository.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse(
                "",
                "Story deleted successfully.");
        }
        public async Task<ApiResponse<List<StoryViewerResponse>>> GetStoryViewersAsync(
    Guid storyId,
    Guid currentUserId)
        {
            var story = await _storyRepository.GetByIdAsync(storyId);

            if (story == null)
                return ApiResponse<List<StoryViewerResponse>>
                    .FailureResponse("Story not found.");

            if (story.UserId != currentUserId)
                return ApiResponse<List<StoryViewerResponse>>
                    .FailureResponse("Unauthorized.");

            var viewers = await _storyRepository.GetStoryViewersAsync(storyId);

            var result = viewers.Select(v => new StoryViewerResponse
            {
                ViewerId = v.ViewerId,
                Username = v.Viewer.Username,
                ProfileImageUrl = v.Viewer.ProfileImageUrl,
                ViewedAt = v.CreatedAt
            }).ToList();

            return ApiResponse<List<StoryViewerResponse>>
                .SuccessResponse(result, "Story viewers fetched successfully.");
        }
    }
}
