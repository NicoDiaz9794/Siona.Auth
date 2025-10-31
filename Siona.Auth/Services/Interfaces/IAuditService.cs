namespace Siona.Auth.Services.Interfaces
{
	public interface IAuditService
	{
		Task LogUserActionAsync(int userId, int sessionId, string ip, string module, string action, string details, string accessToken);
		Task LogErrorAsync(int userId, int sessionId, string ip, string module, string type, string action, string message, string stackTrace, string accessToken);
	}
}