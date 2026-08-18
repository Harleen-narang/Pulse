using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task<User?> GetByUsernameAsync(string username);

        Task AddAsync(User user);

        Task SaveChangesAsync();
        Task<User?> GetByIdAsync(Guid id);
        Task UpdateAsync(User user);
        Task<List<User>> SearchUsersAsync(string keyword);

    }
}
