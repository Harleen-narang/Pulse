using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface ICommentRepository
    {
        Task AddAsync(Comment comment);

        Task<List<Comment>> GetCommentsAsync(Guid postId);

        Task<Comment?> GetByIdAsync(Guid commentId);

        Task RemoveAsync(Comment comment);

        Task<int> GetCommentsCountAsync(Guid postId);

        Task SaveChangesAsync();
        
    }
}
