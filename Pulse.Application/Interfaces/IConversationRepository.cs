using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IConversationRepository
    {
        Task<Conversation?> GetByIdAsync(Guid id);

        Task<Conversation?> GetConversationBetweenUsersAsync(Guid user1, Guid user2);

        Task<List<Conversation>> GetUserConversationsAsync(Guid userId);

        Task AddAsync(Conversation conversation);

        Task SaveChangesAsync();
    }
}
