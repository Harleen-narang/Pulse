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
    public class PostLikeRepository : IPostLikeRepository
    {
        private readonly ApplicationDbContext _context;

        public PostLikeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PostLike?> GetLikeAsync(Guid postId, Guid userId)
        {
            return await _context.PostLikes
                .FirstOrDefaultAsync(x => x.PostId == postId && x.UserId == userId);
        }

        public async Task AddAsync(PostLike like)
        {
            await _context.PostLikes.AddAsync(like);
        }

        public Task RemoveAsync(PostLike like)
        {
            _context.PostLikes.Remove(like);
            return Task.CompletedTask;
        }

        public async Task<int> GetLikesCountAsync(Guid postId)
        {
            return await _context.PostLikes
                .CountAsync(x => x.PostId == postId);
        }

        public async Task<bool> IsLikedAsync(Guid postId, Guid userId)
        {
            return await _context.PostLikes
                .AnyAsync(x => x.PostId == postId && x.UserId == userId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
