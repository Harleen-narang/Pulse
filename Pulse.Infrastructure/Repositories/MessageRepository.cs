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
    public class MessageRepository : IMessageRepository
    {
        private readonly ApplicationDbContext _context;

        public MessageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Message message)
        {
            await _context.Messages.AddAsync(message);
        }

        public async Task<List<Message>> GetConversationMessagesAsync(Guid conversationId)
        {
            return await _context.Messages
                .Include(x => x.Sender)
                .Where(x => x.ConversationId == conversationId)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task MarkAsSeenAsync(Guid conversationId, Guid currentUserId)
        {
            Console.WriteLine("Conversation : " + conversationId);
Console.WriteLine("Current User : " + currentUserId);
            var messages = await _context.Messages
                .Where(x =>
                    x.ConversationId == conversationId &&
                    x.SenderId != currentUserId &&
                    !x.IsRead)
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = true;
                message.SeenAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }
        public async Task<int> GetUnreadConversationCountAsync(Guid currentUserId)
        {
            return await _context.Messages
                .Where(x =>
                    !x.IsRead &&
                    x.SenderId != currentUserId &&
                    x.Conversation.Participants.Any(p => p.UserId == currentUserId))
                .Select(x => x.ConversationId)
                .Distinct()
                .CountAsync();
        }
    }
}
