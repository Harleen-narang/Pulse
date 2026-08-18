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
    public class ConversationRepository : IConversationRepository
    {
        private readonly ApplicationDbContext _context;

        public ConversationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Conversation conversation)
        {
            await _context.Conversations.AddAsync(conversation);
        }

        public async Task<Conversation?> GetByIdAsync(Guid id)
        {
            return await _context.Conversations
                .Include(x => x.Participants)
                .Include(x => x.Messages)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Conversation>> GetUserConversationsAsync(Guid userId)
        {
            return await _context.Conversations
                .Include(x => x.Participants)
                    .ThenInclude(x => x.User)
                .Include(x => x.Messages)
                .Where(x => x.Participants.Any(p => p.UserId == userId))
                .OrderByDescending(x => x.Messages.Max(m => (DateTime?)m.CreatedAt))
                .ToListAsync();
        }

        public async Task<Conversation?> GetConversationBetweenUsersAsync(Guid user1, Guid user2)
        {
            return await _context.Conversations
                .Include(x => x.Participants)
                .FirstOrDefaultAsync(x =>
                    x.Participants.Any(p => p.UserId == user1) &&
                    x.Participants.Any(p => p.UserId == user2));
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
