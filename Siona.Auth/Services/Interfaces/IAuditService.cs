namespace Siona.Auth.Services.Interfaces
{
    public interface IAuditService
    {
        Task LogUserActionAsync(int sessionId, string action, string details);
        Task LogErrorAsync(int sessionId, string type, string action, string message, string stackTrace);
    }
}
