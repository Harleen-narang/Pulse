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
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.Username == username);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);

            await Task.CompletedTask;
        }
        public async Task<List<User>> SearchUsersAsync(string keyword)
        {
            return await _context.Users
               .Where(x =>
                            x.IsActive &&
                            (
                                x.Username.Contains(keyword) ||
                                x.FirstName.Contains(keyword) ||
                                x.LastName.Contains(keyword)
                            ))
                        .OrderBy(x => x.Username)
                        .Take(20)
                        .ToListAsync();
        }
    }
}
