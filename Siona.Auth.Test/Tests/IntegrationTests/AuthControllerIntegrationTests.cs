using Microsoft.Extensions.DependencyInjection;
using Moq;
using Siona.Auth.Data.Context;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Models.Entities;
using System.Net;
using System.Net.Http.Json;

namespace Siona.Auth.Test.Tests.IntegrationTests
{
	public class AuthControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>, IDisposable
	{
		private readonly CustomWebApplicationFactory _factory;
		private readonly HttpClient _client;

		public AuthControllerIntegrationTests(CustomWebApplicationFactory factory)
		{
			_factory = factory;
			_client = factory.CreateClient();
		}

		[Fact]
		public async Task Login_ShouldReturnOk_WhenUserIsAuthenticated()
		{
			_factory.GraphUserServiceMock
				.Setup(g => g.GetUserByPrincipalNameAsync(It.IsAny<string>(), "test@domain.com"))
				.ReturnsAsync(new GraphUserDto { JobTitle = "Developer", Department = "IT" });

			var request = new { GraphAccessToken = "fake-graph-token" };

			var response = await _client.PostAsJsonAsync("/api/Auth/login", request);

			Assert.Equal(HttpStatusCode.OK, response.StatusCode);

			var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
			Assert.NotNull(result);
			Assert.True(result.IsActive);
			Assert.True(result.SessionId > 0);
		}

		[Fact]
		public async Task RegisterOrUpdateUser_ShouldReturnOk_WithNewUser()
		{
			var userDto = new UserDto
			{
				AzureId = "new-azure-id-" + Guid.NewGuid(),
				UserName = "Test",
				UserSurname = "User",
				UserEmail = $"test-{Guid.NewGuid()}@example.com",
				UserJobTitle = "Developer",
				UserDepartment = "IT",
				UserRole = "Admin",
				AccessToken = "fake-token"
			};

			var response = await _client.PutAsJsonAsync("/api/Auth/user", userDto);

			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		}

		[Fact]
		public async Task RegisterOrUpdateUser_ShouldReturnBadRequest_WhenInvalid()
		{
			var userDto = new UserDto
			{
				AzureId = "",
				UserName = "",
				UserSurname = "",
				UserEmail = "not-an-email",
				AccessToken = "fake-token"
			};

			var response = await _client.PutAsJsonAsync("/api/Auth/user", userDto);

			Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		}

		[Fact]
		public async Task StartSession_ShouldReturnOk_WhenValid()
		{
			// First create a user
			using var scope = _factory.Services.CreateScope();
			var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
			var user = new User
			{
				AzureId = "session-test-azure",
				UserName = "Test",
				UserSurname = "User",
				UserEmail = "session-test@example.com",
				UserRole = "Admin"
			};
			db.Users.Add(user);
			await db.SaveChangesAsync();

			var sessionDto = new SessionDto
			{
				UserId = user.UserId,
				SessionToken = "test-token",
				SessionIp = "127.0.0.1",
				SessionDeviceInfo = "Chrome"
			};

			var response = await _client.PostAsJsonAsync("/api/Auth/session", sessionDto);

			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		}

		[Fact]
		public async Task StartSession_ShouldReturnBadRequest_WhenInvalid()
		{
			var sessionDto = new SessionDto
			{
				UserId = 0,
				SessionToken = "",
				SessionIp = "",
				SessionDeviceInfo = ""
			};

			var response = await _client.PostAsJsonAsync("/api/Auth/session", sessionDto);

			Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		}

		[Fact]
		public async Task EndSession_ShouldReturnNoContent_WhenValid()
		{
			// Create user and session first
			using var scope = _factory.Services.CreateScope();
			var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
			var user = new User
			{
				AzureId = "end-session-azure-" + Guid.NewGuid(),
				UserName = "Test",
				UserSurname = "User",
				UserEmail = $"end-{Guid.NewGuid()}@example.com",
				UserRole = "Admin"
			};
			db.Users.Add(user);
			await db.SaveChangesAsync();

			var session = new UserSession
			{
				UserId = user.UserId,
				SessionToken = "token",
				SessionStart = DateTime.UtcNow,
				SessionIp = "127.0.0.1",
				SessionDeviceInfo = "Chrome"
			};
			db.UserSessions.Add(session);
			await db.SaveChangesAsync();

			var logoutDto = new LogoutDto
			{
				UserId = user.UserId,
				SessionId = session.SessionId,
				Reason = "manual"
			};

			var request = new HttpRequestMessage(HttpMethod.Delete, "/api/Auth/session")
			{
				Content = JsonContent.Create(logoutDto)
			};

			var response = await _client.SendAsync(request);

			Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
		}

		[Fact]
		public async Task HealthCheck_ShouldReturnOk()
		{
			var response = await _client.GetAsync("/health");

			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		}

		[Fact]
		public async Task Root_ShouldReturnOk()
		{
			var response = await _client.GetAsync("/");

			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
			var content = await response.Content.ReadAsStringAsync();
			Assert.Contains("Siona.Auth", content);
		}

		public void Dispose()
		{
			_client.Dispose();
		}
	}
}
