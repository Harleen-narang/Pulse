using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IMessageRepository
    {
        Task AddAsync(Message message);

        Task<List<Message>> GetConversationMessagesAsync(Guid conversationId);

        Task SaveChangesAsync();
        Task MarkAsSeenAsync(Guid conversationId, Guid currentUserId);
        Task<int> GetUnreadConversationCountAsync(Guid currentUserId);
    }
}
