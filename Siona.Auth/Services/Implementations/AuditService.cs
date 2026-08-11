using System.Net.Http.Headers;
using Siona.Auth.Services.Interfaces;

namespace Siona.Auth.Services.Implementations
{
	public class AuditService(HttpClient httpClient, IConfiguration configuration, ILogger<AuditService> logger) : IAuditService
	{
		private readonly HttpClient _httpClient = httpClient;
		private readonly ILogger<AuditService> _logger = logger;
		private readonly string _baseUrl = configuration["AuditService:BaseUrl"]!;

		public async Task LogUserActionAsync(int userId, int sessionId, string ip, string module, string action, string details, string accessToken)
		{
			try
			{
				var payload = new
				{
					userId,
					sessionId,
					logIp = ip,
					logModule = module,
					logAction = action,
					logDetails = details
				};

				var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/api/Audit/UserActionLogs")
				{
					Content = JsonContent.Create(payload)
				};

				request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

				var response = await _httpClient.SendAsync(request);
				response.EnsureSuccessStatusCode();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to log user action for UserId={UserId}, Action={Action}", userId, action);
			}
		}

		public async Task LogErrorAsync(int userId, int sessionId, string ip, string module, string type, string action, string message, string stackTrace, string accessToken)
		{
			try
			{
				var payload = new
				{
					userId,
					sessionId,
					errorIp = ip,
					errorModule = module,
					errorType = type,
					errorAction = action,
					errorMessage = message,
					errorStackTrace = stackTrace
				};

				var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/api/Audit/ErrorLogs")
				{
					Content = JsonContent.Create(payload)
				};

				request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

				var response = await _httpClient.SendAsync(request);
				response.EnsureSuccessStatusCode();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to log error for UserId={UserId}, Module={Module}", userId, module);
			}
		}
	}
}