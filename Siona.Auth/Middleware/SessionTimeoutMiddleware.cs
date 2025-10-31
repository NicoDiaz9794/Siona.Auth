using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Services.Interfaces;
using Siona.Auth.Utils;

namespace Siona.Auth.Middleware
{
	public class SessionTimeoutMiddleware(RequestDelegate next)
	{
		private readonly RequestDelegate _next = next;
		private readonly TimeSpan _timeout = TimeSpan.FromMinutes(30);

		public async Task InvokeAsync(HttpContext context, ISessionRepository sessionRepository, IAuditService auditService)
		{
			if (context.User.Identity?.IsAuthenticated == true)
			{
				var sessionIdClaim = context.User.FindFirst("sessionId")?.Value;
				var userIdClaim = context.User.FindFirst("userId")?.Value;

				if (int.TryParse(sessionIdClaim, out int sessionId) && int.TryParse(userIdClaim, out int userId))
				{
					var session = await sessionRepository.GetSessionByIdAsync(sessionId);

					if (session != null && session.SessionEnd == null)
					{
						var lastActivity = session.SessionStart;
						var now = DateTimeHelper.GetColombiaTime();

						if (now - lastActivity > _timeout)
						{
							await sessionRepository.EndSessionAsync(session);

							// Obtener el access token del header
							var accessToken = context.Request.Headers.Authorization.ToString()
								.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

							await auditService.LogUserActionAsync(userId, sessionId,"1:0", "Autenticacion", "AutoLogout", "Session ended due to inactivity", accessToken);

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
