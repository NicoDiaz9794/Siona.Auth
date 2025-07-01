using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Siona.Auth.Services.Interfaces;

namespace Siona.Auth.Services.Implementations
{
    public class AuditService : IAuditService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AuditService(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _baseUrl = configuration["AuditService:BaseUrl"]!;
        }

        public async Task LogUserActionAsync(int sessionId, string action, string details)
        {
            var payload = new
            {
                sessionId,
                logAction = action,
                logDetails = details
            };

            await _httpClient.PostAsJsonAsync($"{_baseUrl}/api/UserActionLogs", payload);
        }

        public async Task LogErrorAsync(int sessionId, string type, string action, string message, string stackTrace)
        {
            var payload = new
            {
                sessionId,
                errorType = type,
                errorAction = action,
                errorMessage = message,
                errorStackTrace = stackTrace
            };

            await _httpClient.PostAsJsonAsync($"{_baseUrl}/api/ErrorLogs", payload);
        }
    }
}
