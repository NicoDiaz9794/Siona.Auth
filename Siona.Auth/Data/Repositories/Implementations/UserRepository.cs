using Microsoft.EntityFrameworkCore;
using Siona.Auth.Data.Context;
using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Models.Entities;

namespace Siona.Auth.Data.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByAzureIdAsync(string azureId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.AzureId == azureId);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserEmail == email);
        }

        public async Task<User> AddAsync(User user)
        {
            _context.Users.Add(user);
            await SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await SaveChangesAsync();
            return user;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
