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

        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _authService = new AuthService(
                _userRepoMock.Object,
                _sessionRepoMock.Object,
                _auditServiceMock.Object,
                _mapperMock.Object
            );
        }

        [Fact]
        public async Task RegisterOrUpdateUserAsync_ShouldAddNewUser_WhenUserDoesNotExist()
        {
            // Arrange
            var userDto = new UserDto
            {
                AzureId = "azure-123",
                UserName = "John",
                UserSurname = "Doe",
                UserEmail = "john@example.com"
            };

            var userEntity = new User { UserId = 1, AzureId = "azure-123" };

            _userRepoMock.Setup(r => r.GetByAzureIdAsync(userDto.AzureId)).ReturnsAsync((User?)null);
            _mapperMock.Setup(m => m.Map<User>(userDto)).Returns(userEntity);
            _userRepoMock.Setup(r => r.AddAsync(userEntity)).ReturnsAsync(userEntity);

            // Act
            var result = await _authService.RegisterOrUpdateUserAsync(userDto);

            // Assert
            Assert.Equal(1, result);
        }

        [Fact]
        public async Task CreateSessionAsync_ShouldReturnSessionId()
        {
            // Arrange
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

            // Act
            var result = await _authService.CreateSessionAsync(sessionDto);

            // Assert
            Assert.Equal(10, result);
        }

        [Fact]
        public async Task EndSessionAsync_ShouldCallEndSession_WhenSessionExists()
        {
            // Arrange
            var logoutDto = new LogoutDto { SessionId = 5 };
            var session = new UserSession { SessionId = 5, SessionEnd = null };

            _sessionRepoMock.Setup(r => r.GetSessionByIdAsync(5)).ReturnsAsync(session);

            // Act
            await _authService.EndSessionAsync(logoutDto);

            // Assert
            _sessionRepoMock.Verify(r => r.EndSessionAsync(session), Times.Once);
        }
        [Fact]
        public async Task LoginAsync_ShouldReturnLoginResponseDto()
        {
            // Arrange
            var claims = new List<Claim>
                {
                new Claim(ClaimTypes.NameIdentifier, "azure-123"),
                new Claim(ClaimTypes.Email, "john@example.com"),
                new Claim(ClaimTypes.Name, "John Doe"),
                new Claim("access_token", "fake-token")
                };

            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);

            var userDto = new UserDto
            {
                AzureId = "azure-123",
                UserEmail = "john@example.com",
                UserName = "John",
                UserSurname = "Doe"
            };

            var userEntity = new User { UserId = 1, AzureId = "azure-123" };
            var sessionEntity = new UserSession { SessionId = 10, UserId = 1 };
            var previousSessions = new List<UserSession>
            {
            new UserSession { SessionStart = DateTime.UtcNow.AddDays(-1), SessionEnd = DateTime.UtcNow.AddHours(-12) }
            };

            _userRepoMock.Setup(r => r.GetByAzureIdAsync("azure-123")).ReturnsAsync((User?)null);
            _mapperMock.Setup(m => m.Map<User>(It.IsAny<UserDto>())).Returns(userEntity);
            _userRepoMock.Setup(r => r.AddAsync(userEntity)).ReturnsAsync(userEntity);
            _mapperMock.Setup(m => m.Map<UserSession>(It.IsAny<SessionDto>())).Returns(sessionEntity);
            _sessionRepoMock.Setup(r => r.CreateSessionAsync(It.IsAny<UserSession>())).ReturnsAsync(sessionEntity);
            _sessionRepoMock.Setup(r => r.GetActiveSessionsByUserIdAsync(1)).ReturnsAsync(previousSessions);

            // Act
            var result = await _authService.LoginAsync(principal, "127.0.0.1", "Chrome");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.UserId);
            Assert.Equal(10, result.SessionId);
            Assert.Equal("127.0.0.1", result.Ip);
            Assert.Equal("Chrome", result.Device);
            Assert.NotNull(result.LastLogin);
        }
    }
}
