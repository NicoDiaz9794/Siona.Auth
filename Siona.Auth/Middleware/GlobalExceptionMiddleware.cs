using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace Siona.Auth.Middleware
{
	public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
	{
		private readonly RequestDelegate _next = next;
		private readonly ILogger<GlobalExceptionMiddleware> _logger = logger;

		private static readonly JsonSerializerOptions _jsonOptions = new()
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		};

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (Exception ex)
			{
				await HandleExceptionAsync(context, ex);
			}
		}

		private async Task HandleExceptionAsync(HttpContext context, Exception exception)
		{
			var (statusCode, title) = exception switch
			{
				UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Unauthorized"),
				ArgumentException => (HttpStatusCode.BadRequest, "Bad Request"),
				KeyNotFoundException => (HttpStatusCode.NotFound, "Not Found"),
				InvalidOperationException => (HttpStatusCode.Conflict, "Conflict"),
				_ => (HttpStatusCode.InternalServerError, "Internal Server Error")
			};

			_logger.LogError(exception, "Unhandled exception: {Message} | Path: {Path}", exception.Message, context.Request.Path);

			var problemDetails = new ProblemDetails
			{
				Status = (int)statusCode,
				Title = title,
				Detail = exception.Message,
				Instance = context.Request.Path
			};

			context.Response.StatusCode = (int)statusCode;
			context.Response.ContentType = "application/problem+json";

			await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails, _jsonOptions));
		}
	}
}
