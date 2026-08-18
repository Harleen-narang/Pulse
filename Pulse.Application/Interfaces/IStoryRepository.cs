using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IStoryRepository
    {
        Task AddAsync(Story story);

        Task<Story?> GetByIdAsync(Guid storyId);

        Task<List<Story>> GetFeedStoriesAsync(Guid currentUserId);

        Task<List<Story>> GetUserStoriesAsync(Guid userId);

        Task<List<StoryView>> GetStoryViewersAsync(Guid storyId);

        Task AddViewAsync(StoryView storyView);

        Task RemoveAsync(Story story);

        Task SaveChangesAsync();
    }
}
