using Pulse.Application.Common;
using Pulse.Application.DTOs.Story;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IStoryService
    {
        Task<ApiResponse<StoryResponse>> CreateStoryAsync(
            Guid currentUserId,
            CreateStoryRequest request);

        Task<ApiResponse<List<StoryFeedResponse>>> GetFeedStoriesAsync(
            Guid currentUserId);

        Task<ApiResponse<List<StoryResponse>>> GetUserStoriesAsync(
            Guid userId,
            Guid currentUserId);

        Task<ApiResponse<string>> ViewStoryAsync(
            Guid storyId,
            Guid currentUserId);

        Task<ApiResponse<string>> DeleteStoryAsync(
            Guid storyId,
            Guid currentUserId);

        Task<ApiResponse<List<StoryViewerResponse>>> GetStoryViewersAsync(
            Guid storyId,
            Guid currentUserId);
    }
}
