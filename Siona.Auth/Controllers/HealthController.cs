using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

namespace Siona.Auth.Controllers
{
	[ApiController]
	[Route("health")]
	public class HealthController(HealthCheckService healthCheckService) : ControllerBase
	{
		private readonly HealthCheckService _healthCheckService = healthCheckService;

		private static readonly JsonSerializerOptions _jsonOptions = new()
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			WriteIndented = true
		};

		[HttpGet]
		public async Task<IActionResult> Get()
		{
			var report = await _healthCheckService.CheckHealthAsync();

			var response = new
			{
				status = report.Status.ToString(),
				totalDuration = report.TotalDuration.TotalMilliseconds + "ms",
				checks = report.Entries.Select(e => new
				{
					name = e.Key,
					status = e.Value.Status.ToString(),
					duration = e.Value.Duration.TotalMilliseconds + "ms",
					description = e.Value.Description,
					exception = e.Value.Exception?.Message
				})
			};

			var statusCode = report.Status == HealthStatus.Healthy
				? StatusCodes.Status200OK
				: StatusCodes.Status503ServiceUnavailable;

			return StatusCode(statusCode, response);
		}

		[HttpGet("/")]
		public IActionResult Root() => Ok("API Siona.Auth funcionando");
	}
}
