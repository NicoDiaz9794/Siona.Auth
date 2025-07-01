using Microsoft.EntityFrameworkCore;
using Siona.Auth.Data.Context;
using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Models.Entities;

namespace Siona.Auth.Data.Repositories.Implementations
{
    public class SessionRepository : ISessionRepository
    {
        private readonly ApplicationDbContext _context;

        public SessionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserSession> CreateSessionAsync(UserSession session)
        {
            _context.UserSessions.Add(session);
            await SaveChangesAsync();
            return session;
        }

        public async Task<UserSession?> GetSessionByIdAsync(int sessionId)
        {
            return await _context.UserSessions.FindAsync(sessionId);
        }

        public async Task<IEnumerable<UserSession>> GetActiveSessionsByUserIdAsync(int userId)
        {
            return await _context.UserSessions
                .Where(s => s.UserId == userId && s.SessionEnd == null)
                .ToListAsync();
        }

        public async Task EndSessionAsync(UserSession session)
        {
            session.SessionEnd = DateTime.UtcNow;
            _context.UserSessions.Update(session);
            await SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
