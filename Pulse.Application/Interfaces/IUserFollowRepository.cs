using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IUserFollowRepository
    {
        Task<bool> IsFollowingAsync(Guid followerId, Guid followingId);

        Task AddAsync(UserFollow follow);

        Task<UserFollow?> GetFollowAsync(Guid followerId, Guid followingId);

        Task RemoveAsync(UserFollow follow);

        Task SaveChangesAsync();
        Task<List<UserFollow>> GetFollowersAsync(Guid userId);

        Task<List<UserFollow>> GetFollowingAsync(Guid userId);

        Task<int> GetFollowersCountAsync(Guid userId);

        Task<int> GetFollowingCountAsync(Guid userId);
    }
}
