namespace Siona.Auth.Services.Interfaces
{
	public interface IAuditService
	{
		Task LogUserActionAsync(int userId, int sessionId, string action, string details, string accessToken);
		Task LogErrorAsync(int userId, int sessionId, string type, string action, string message, string stackTrace, string accessToken);
	}
}
