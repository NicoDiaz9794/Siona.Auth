using Siona.Auth.Models.Entities;

namespace Siona.Auth.Data.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<UserSession> CreateSessionAsync(UserSession session);
        Task<UserSession?> GetSessionByIdAsync(int sessionId);
        Task<IEnumerable<UserSession>> GetActiveSessionsByUserIdAsync(int userId);
        Task EndSessionAsync(UserSession session);
        Task SaveChangesAsync();
    }
}
