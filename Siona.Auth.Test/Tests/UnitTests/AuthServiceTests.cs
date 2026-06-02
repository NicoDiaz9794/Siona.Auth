using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Moq;
using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Models.Entities;
using Siona.Auth.Services.Implementations;
using Siona.Auth.Services.Interfaces;
using System.Security.Claims;

namespace Siona.Auth.Test.Tests.UnitTests
{
	public class AuthServiceTests
	{
		private readonly Mock<IUserRepository> _userRepoMock = new();
		private readonly Mock<ISessionRepository> _sessionRepoMock = new();
		private readonly Mock<IAuditService> _auditServiceMock = new();
		private readonly Mock<IMapper> _mapperMock = new();
		private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock = new();
		private readonly Mock<IGraphUserService> _graphUserServiceMock = new();

		private readonly AuthService _authService;

		public AuthServiceTests()
		{
			var claims = new List<Claim>
			{
				new("name", "Bryan C"),
				new("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn", "bryan@domain.com"),
				new("http://schemas.microsoft.com/identity/claims/objectidentifier", "abc-123"),
				new("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname", "Castañeda"),
				new("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname", "Bryan"),
				new("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "Admin")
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
				_graphUserServiceMock.Object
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

			Assert.Equal(userEntity, result);
			_userRepoMock.Verify(r => r.AddAsync(userEntity), Times.Once);
		}

		[Fact]
		public async Task RegisterOrUpdateUserAsync_ShouldUpdateUser_WhenUserExists()
		{
			var userDto = new UserDto
			{
				AzureId = "azure-123",
				UserName = "John",
				UserSurname = "Doe",
				UserEmail = "john@example.com",
				UserJobTitle = "Developer",
				UserDepartment = "IT",
				UserRole = "Admin",
				AccessToken = "fake-token"
			};

			var existingUser = new User { UserId = 1, AzureId = "azure-123" };

			_userRepoMock.Setup(r => r.GetByAzureIdAsync(userDto.AzureId)).ReturnsAsync(existingUser);
			_userRepoMock.Setup(r => r.UpdateAsync(existingUser)).ReturnsAsync(existingUser);

			var result = await _authService.RegisterOrUpdateUserAsync(userDto);

			Assert.Equal(existingUser, result);
			_userRepoMock.Verify(r => r.UpdateAsync(existingUser), Times.Once);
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
		public async Task EndSessionAsync_ShouldCallEndSession_WhenSessionExistsAndNotEnded()
		{
			var logoutDto = new LogoutDto { SessionId = 5, UserId = 1, Reason = "manual" };
			var session = new UserSession { SessionId = 5, SessionEnd = null };

			_sessionRepoMock.Setup(r => r.GetSessionByIdAsync(5)).ReturnsAsync(session);

			await _authService.EndSessionAsync(logoutDto);

			_sessionRepoMock.Verify(r => r.EndSessionAsync(session), Times.Once);
		}

		[Fact]
		public async Task LoginAsync_ShouldReturnLoginResponseDto_WhenUserIsActive()
		{
			var userEntity = new User
			{
				UserId = 1,
				AzureId = "abc-123",
				UserEmail = "bryan@domain.com",
				UserName = "Bryan",
				UserSurname = "Castañeda",
				UserJobTitle = "Developer",
				UserDepartment = "IT",
				UserRole = "Admin",
				UserActive = true,
				UserTour = false
			};

			var graphUser = new GraphUserDto
			{
				JobTitle = "Developer",
				Department = "IT"
			};

			var sessionEntity = new UserSession { SessionId = 10, UserId = 1 };
			var previousSessions = new List<UserSession>
			{
				new() { SessionStart = DateTime.Now.AddDays(-1) }
			};

			_graphUserServiceMock.Setup(g => g.GetUserByPrincipalNameAsync("graph-token", "bryan@domain.com"))
				.ReturnsAsync(graphUser);

			_userRepoMock.Setup(r => r.GetByAzureIdAsync("abc-123")).ReturnsAsync((User?)null);
			_mapperMock.Setup(m => m.Map<User>(It.IsAny<UserDto>())).Returns(userEntity);
			_userRepoMock.Setup(r => r.AddAsync(userEntity)).ReturnsAsync(userEntity);
			_mapperMock.Setup(m => m.Map<UserSession>(It.IsAny<SessionDto>())).Returns(sessionEntity);
			_sessionRepoMock.Setup(r => r.CreateSessionAsync(It.IsAny<UserSession>())).ReturnsAsync(sessionEntity);
			_sessionRepoMock.Setup(r => r.GetActiveSessionsByUserIdAsync(1)).ReturnsAsync(previousSessions);

			var result = await _authService.LoginAsync(_httpContextAccessorMock.Object.HttpContext.User, "Chrome", "graph-token");

			Assert.NotNull(result);
			Assert.Equal(1, result.UserId);
			Assert.Equal(10, result.SessionId);
			Assert.Equal("Chrome", result.Device);
			Assert.NotNull(result.LastLogin);
		}

		[Fact]
		public async Task EndSessionAsync_ShouldNotCallEndSession_WhenSessionDoesNotExist()
		{
			var logoutDto = new LogoutDto { SessionId = 99, UserId = 1, Reason = "manual" };

			_sessionRepoMock.Setup(r => r.GetSessionByIdAsync(99)).ReturnsAsync((UserSession?)null);

			await _authService.EndSessionAsync(logoutDto);

			_sessionRepoMock.Verify(r => r.EndSessionAsync(It.IsAny<UserSession>()), Times.Never);
		}

		[Fact]
		public async Task EndSessionAsync_ShouldNotCallEndSession_WhenSessionAlreadyEnded()
		{
			var logoutDto = new LogoutDto { SessionId = 5, UserId = 1, Reason = "manual" };
			var session = new UserSession { SessionId = 5, SessionEnd = DateTime.UtcNow };

			_sessionRepoMock.Setup(r => r.GetSessionByIdAsync(5)).ReturnsAsync(session);

			await _authService.EndSessionAsync(logoutDto);

			_sessionRepoMock.Verify(r => r.EndSessionAsync(It.IsAny<UserSession>()), Times.Never);
		}

		[Fact]
		public async Task LoginAsync_ShouldThrowUnauthorized_WhenUserIsNotAuthenticated()
		{
			var unauthenticatedUser = new ClaimsPrincipal(new ClaimsIdentity());

			await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
				_authService.LoginAsync(unauthenticatedUser, "Chrome", "graph-token"));
		}

		[Fact]
		public async Task LoginAsync_ShouldReturnInactiveResponse_WhenUserIsNotActive()
		{
			var userEntity = new User
			{
				UserId = 1,
				AzureId = "abc-123",
				UserEmail = "bryan@domain.com",
				UserName = "Bryan",
				UserSurname = "Castañeda",
				UserJobTitle = "Developer",
				UserDepartment = "IT",
				UserRole = "Admin",
				UserActive = false,
				UserTour = false
			};

			var graphUser = new GraphUserDto
			{
				JobTitle = "Developer",
				Department = "IT"
			};

			_graphUserServiceMock.Setup(g => g.GetUserByPrincipalNameAsync("graph-token", "bryan@domain.com"))
				.ReturnsAsync(graphUser);

			_userRepoMock.Setup(r => r.GetByAzureIdAsync("abc-123")).ReturnsAsync((User?)null);
			_mapperMock.Setup(m => m.Map<User>(It.IsAny<UserDto>())).Returns(userEntity);
			_userRepoMock.Setup(r => r.AddAsync(userEntity)).ReturnsAsync(userEntity);
			_sessionRepoMock.Setup(r => r.GetSessionByIdAsync(0)).ReturnsAsync((UserSession?)null);

			var result = await _authService.LoginAsync(_httpContextAccessorMock.Object.HttpContext.User, "Chrome", "graph-token");

			Assert.NotNull(result);
			Assert.Equal(0, result.SessionId);
			Assert.False(result.IsActive);
			Assert.Null(result.LastLogin);
		}

		[Fact]
		public async Task RegisterOrUpdateUserAsync_ShouldUpdateFields_WhenUserExists()
		{
			var userDto = new UserDto
			{
				AzureId = "azure-123",
				UserName = "Updated",
				UserSurname = "Name",
				UserEmail = "updated@example.com",
				UserJobTitle = "Manager",
				UserDepartment = "HR",
				UserRole = "User",
				AccessToken = "fake-token"
			};

			var existingUser = new User
			{
				UserId = 1,
				AzureId = "azure-123",
				UserName = "Old",
				UserSurname = "Old",
				UserEmail = "old@example.com"
			};

			_userRepoMock.Setup(r => r.GetByAzureIdAsync(userDto.AzureId)).ReturnsAsync(existingUser);
			_userRepoMock.Setup(r => r.UpdateAsync(existingUser)).ReturnsAsync(existingUser);

			var result = await _authService.RegisterOrUpdateUserAsync(userDto);

			Assert.Equal("Updated", result.UserName);
			Assert.Equal("Name", result.UserSurname);
			Assert.Equal("updated@example.com", result.UserEmail);
			Assert.Equal("Manager", result.UserJobTitle);
			Assert.Equal("HR", result.UserDepartment);
			Assert.Equal("User", result.UserRole);
			Assert.True(result.UserTour);
			Assert.NotNull(result.UserModificationDate);
		}
	}
}