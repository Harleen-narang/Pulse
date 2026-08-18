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
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _context;

        public CommentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
        }

        public async Task<List<Comment>> GetCommentsAsync(Guid postId)
        {
            return await _context.Comments
                .Include(x => x.User)

                .Include(x => x.Replies)
                    .ThenInclude(r => r.User)

                .Where(x => x.PostId == postId)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<Comment?> GetByIdAsync(Guid commentId)
        {
            return await _context.Comments
                .Include(x => x.User)
                .Include(x => x.Replies)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(x => x.Id == commentId);
        }

        public Task RemoveAsync(Comment comment)
        {
            _context.Comments.Remove(comment);
            return Task.CompletedTask;
        }

        public async Task<int> GetCommentsCountAsync(Guid postId)
        {
            return await _context.Comments
                .CountAsync(x => x.PostId == postId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        //public async Task<int> GetCommentCountAsync(Guid postId)
        //{
        //    return await _context.Comments
        //        .CountAsync(x => x.PostId == postId);
        //}

    }
}
