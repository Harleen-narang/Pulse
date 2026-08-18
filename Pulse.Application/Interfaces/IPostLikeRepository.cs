using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IPostLikeRepository
    {
        Task<PostLike?> GetLikeAsync(Guid postId, Guid userId);

        Task AddAsync(PostLike like);

        Task RemoveAsync(PostLike like);

        Task<int> GetLikesCountAsync(Guid postId);

        Task<bool> IsLikedAsync(Guid postId, Guid userId);

        Task SaveChangesAsync();
    }
}
