using Microsoft.AspNetCore.Http;
using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Services.Interfaces;
using System.Security.Claims;

namespace Siona.Auth.Middleware
{
    public class SessionTimeoutMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly TimeSpan _timeout = TimeSpan.FromMinutes(30);

        public SessionTimeoutMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ISessionRepository sessionRepository, IAuditService auditService)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var sessionIdClaim = context.User.FindFirst("sessionId")?.Value;

                if (int.TryParse(sessionIdClaim, out int sessionId))
                {
                    var session = await sessionRepository.GetSessionByIdAsync(sessionId);

                    if (session != null && session.SessionEnd == null)
                    {
                        var lastActivity = session.SessionStart;
                        var now = DateTime.UtcNow;

                        if (now - lastActivity > _timeout)
                        {
                            await sessionRepository.EndSessionAsync(session);
                            await auditService.LogUserActionAsync(sessionId, "AutoLogout", "Session ended due to inactivity");
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            await context.Response.WriteAsync("Session expired due to inactivity.");
                            return;
                        }
                        else
                        {
                            session.SessionStart = now;
                            await sessionRepository.SaveChangesAsync();
                        }
                    }
                }
            }

            await _next(context);
        }
    }
}
