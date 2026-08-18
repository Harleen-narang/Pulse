using Microsoft.EntityFrameworkCore;
using Pulse.Application.Interfaces;
using Pulse.Domain.Entities;
using Pulse.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Infrastructure.Repositories
{
    public class StoryRepository : IStoryRepository
    {
        private readonly ApplicationDbContext _context;

        public StoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Story story)
        {
            await _context.Stories.AddAsync(story);
        }

        public async Task<Story?> GetByIdAsync(Guid storyId)
        {
            return await _context.Stories
                .Include(x => x.User)
                .Include(x => x.Views)
                .FirstOrDefaultAsync(x => x.Id == storyId);
        }

        public async Task<List<Story>> GetFeedStoriesAsync(Guid currentUserId)
        {
            var followingIds = await _context.UserFollows
                .Where(x => x.FollowerId == currentUserId)
                .Select(x => x.FollowingId)
                .ToListAsync();

            followingIds.Add(currentUserId);

            return await _context.Stories
                .Include(x => x.User)
                .Include(x => x.Views)
                .Where(x =>
                    followingIds.Contains(x.UserId) &&
                    x.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Story>> GetUserStoriesAsync(Guid userId)
        {
            return await _context.Stories
                .Include(x => x.User)
                .Include(x => x.Views)
                .Where(x =>
                    x.UserId == userId &&
                    x.ExpiresAt > DateTime.UtcNow)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<StoryView>> GetStoryViewersAsync(Guid storyId)
        {
            return await _context.StoryViews
                .Include(x => x.Viewer)
                .Where(x => x.StoryId == storyId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task AddViewAsync(StoryView storyView)
        {
            bool exists = await _context.StoryViews.AnyAsync(x =>
                x.StoryId == storyView.StoryId &&
                x.ViewerId == storyView.ViewerId);

            if (!exists)
            {
                await _context.StoryViews.AddAsync(storyView);
            }
        }

        public Task RemoveAsync(Story story)
        {
            _context.Stories.Remove(story);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
