using Siona.Auth.Models.Entities;

namespace Siona.Auth.Data.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByAzureIdAsync(string azureId);
        Task<User?> GetByEmailAsync(string email);
        Task<User> AddAsync(User user);
        Task<User> UpdateAsync(User user);
        Task SaveChangesAsync();
    }
}
