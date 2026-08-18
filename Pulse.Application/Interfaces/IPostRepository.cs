using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IPostRepository
    {
        Task AddAsync(Post post);

        Task<Post?> GetByIdAsync(Guid id);

        Task SaveChangesAsync();
        Task<List<Post>> GetMyPostsAsync(Guid userId);

        Task<List<Post>> GetUserPostsAsync(Guid userId);

        Task DeleteAsync(Post post);
        Task<List<Post>> GetFeedAsync(Guid userId);
        Task<int> GetPostsCountAsync(Guid userId);
    }
}
