using System.Security.Claims;
using AutoMapper;
using Moq;
using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Models.Entities;
using Siona.Auth.Services.Implementations;
using Siona.Auth.Services.Interfaces;
using Xunit;

namespace Siona.Auth.Tests.UnitTests
{
	public class AuthServiceTests
	{
		private readonly Mock<IUserRepository> _userRepoMock = new();
		private readonly Mock<ISessionRepository> _sessionRepoMock = new();
		private readonly Mock<IAuditService> _auditServiceMock = new();
		private readonly Mock<IMapper> _mapperMock = new();
		private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock = new();
		private readonly Mock<IConfiguration> _configuration = new();

		private readonly AuthService _authService;

		public AuthServiceTests()
		{
			var claims = new List<Claim>
			{
				new("name", "Bryan C"),
				new("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn", "bryan@domain.com"),
				new("http://schemas.microsoft.com/identity/claims/objectidentifier", "abc-123")
			};

			var identity = new ClaimsIdentity(claims, "TestAuthType");
			var user = new ClaimsPrincipal(identity);

			var httpContext = new DefaultHttpContext
			{
				User = user
			};

			httpContext.Request.Headers.Authorization = "Bearer fake-token";

			_httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

			_authService = new AuthService(
				_userRepoMock.Object,
				_sessionRepoMock.Object,
				_auditServiceMock.Object,
				_mapperMock.Object,
				_httpContextAccessorMock.Object,
				_configuration.Object
			);
		}

		[Fact]
		public async Task RegisterOrUpdateUserAsync_ShouldAddNewUser_WhenUserDoesNotExist()
		{
			var userDto = new UserDto
			{
				AzureId = "azure-123",
				UserName = "John",
				UserSurname = "Doe",
				UserEmail = "john@example.com",
				AccessToken = "fake-token"
			};

			var userEntity = new User { UserId = 1, AzureId = "azure-123" };

			_userRepoMock.Setup(r => r.GetByAzureIdAsync(userDto.AzureId)).ReturnsAsync((User?)null);
			_mapperMock.Setup(m => m.Map<User>(userDto)).Returns(userEntity);
			_userRepoMock.Setup(r => r.AddAsync(userEntity)).ReturnsAsync(userEntity);

			var result = await _authService.RegisterOrUpdateUserAsync(userDto);

			Assert.Equal(1, result);
			_userRepoMock.Verify(r => r.AddAsync(userEntity), Times.Once);
		}

		[Fact]
		public async Task CreateSessionAsync_ShouldReturnSessionId()
		{
			var sessionDto = new SessionDto
			{
				UserId = 1,
				SessionToken = "token",
				SessionIp = "127.0.0.1",
				SessionDeviceInfo = "Chrome"
			};

			var session = new UserSession { SessionId = 10, UserId = 1 };

			_mapperMock.Setup(m => m.Map<UserSession>(sessionDto)).Returns(session);
			_sessionRepoMock.Setup(r => r.CreateSessionAsync(It.IsAny<UserSession>())).ReturnsAsync(session);

			var result = await _authService.CreateSessionAsync(sessionDto);

			Assert.Equal(10, result);
			_sessionRepoMock.Verify(r => r.CreateSessionAsync(It.IsAny<UserSession>()), Times.Once);
		}

		[Fact]
		public async Task EndSessionAsync_ShouldCallEndSession_WhenSessionExists()
		{
			var logoutDto = new LogoutDto { SessionId = 5 };
			var session = new UserSession { SessionId = 5, SessionEnd = null };

			_sessionRepoMock.Setup(r => r.GetSessionByIdAsync(5)).ReturnsAsync(session);

			await _authService.EndSessionAsync(logoutDto);

			_sessionRepoMock.Verify(r => r.EndSessionAsync(session), Times.Once);
		}

		[Fact]
		public async Task LoginAsync_ShouldReturnLoginResponseDto()
		{
			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, "azure-123"),
				new Claim(ClaimTypes.Email, "john@example.com"),
				new Claim(ClaimTypes.Name, "John Doe")
			};

			var identity = new ClaimsIdentity(claims, "TestAuth");
			var principal = new ClaimsPrincipal(identity);

			var httpContext = new DefaultHttpContext
			{
				User = principal
			};
			httpContext.Request.Headers["Authorization"] = "Bearer fake-token";
			_httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);

			var userEntity = new User { UserId = 1, AzureId = "azure-123" };
			var sessionEntity = new UserSession { SessionId = 10, UserId = 1 };
			var previousSessions = new List<UserSession>
			{
				new UserSession
				{
					SessionStart = DateTime.Now.AddDays(-1),
					SessionEnd = DateTime.Now.AddHours(-12)
				}
			};

			_userRepoMock.Setup(r => r.GetByAzureIdAsync("azure-123")).ReturnsAsync((User?)null);
			_mapperMock.Setup(m => m.Map<User>(It.Is<UserDto>(u => u.AccessToken == "fake-token"))).Returns(userEntity);
			_userRepoMock.Setup(r => r.AddAsync(userEntity)).ReturnsAsync(userEntity);
			_mapperMock.Setup(m => m.Map<UserSession>(It.IsAny<SessionDto>())).Returns(sessionEntity);
			_sessionRepoMock.Setup(r => r.CreateSessionAsync(It.IsAny<UserSession>())).ReturnsAsync(sessionEntity);
			_sessionRepoMock.Setup(r => r.GetActiveSessionsByUserIdAsync(1)).ReturnsAsync(previousSessions);

			var result = await _authService.LoginAsync(principal, "127.0.0.1", "Chrome");

			Assert.NotNull(result);
			Assert.Equal(1, result.UserId);
			Assert.Equal(10, result.SessionId);
			Assert.Equal("127.0.0.1", result.Ip);
			Assert.Equal("Chrome", result.Device);
			Assert.NotNull(result.LastLogin);

			_userRepoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
			_sessionRepoMock.Verify(r => r.CreateSessionAsync(It.IsAny<UserSession>()), Times.Once);
			_mapperMock.Verify(m => m.Map<User>(It.Is<UserDto>(u => u.AccessToken == "fake-token")), Times.Once);
		}
	}
}
