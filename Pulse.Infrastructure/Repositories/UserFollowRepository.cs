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
    public class UserFollowRepository : IUserFollowRepository
    {
        private readonly ApplicationDbContext _context;

        public UserFollowRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsFollowingAsync(Guid followerId, Guid followingId)
        {
            return await _context.UserFollows
                .AnyAsync(x => x.FollowerId == followerId &&
                               x.FollowingId == followingId);
        }

        public async Task AddAsync(UserFollow follow)
        {
            await _context.UserFollows.AddAsync(follow);
        }

        public async Task<UserFollow?> GetFollowAsync(Guid followerId, Guid followingId)
        {
            return await _context.UserFollows
                .FirstOrDefaultAsync(x =>
                    x.FollowerId == followerId &&
                    x.FollowingId == followingId);
        }

        public Task RemoveAsync(UserFollow follow)
        {
            _context.UserFollows.Remove(follow);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<UserFollow>> GetFollowersAsync(Guid userId)
        {
            return await _context.UserFollows
                .Include(x => x.Follower)
                .Where(x => x.FollowingId == userId)
                .ToListAsync();
        }
        public async Task<List<UserFollow>> GetFollowingAsync(Guid userId)
        {
            return await _context.UserFollows
                .Include(x => x.Following)
                .Where(x => x.FollowerId == userId)
                .ToListAsync();
        }
        public async Task<int> GetFollowersCountAsync(Guid userId)
        {
            return await _context.UserFollows
                .CountAsync(x => x.FollowingId == userId);
        }
        public async Task<int> GetFollowingCountAsync(Guid userId)
        {
            return await _context.UserFollows
                .CountAsync(x => x.FollowerId == userId);
        }
    }
}
