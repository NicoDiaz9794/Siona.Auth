using AutoMapper;
using Microsoft.AspNetCore.Http;
using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Extensions;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Models.Entities;
using Siona.Auth.Services.Interfaces;
using Siona.Auth.Utils;
using System.Security.Claims;

namespace Siona.Auth.Services.Implementations
{
	public class AuthService(
	IUserRepository userRepository,
	ISessionRepository sessionRepository,
	IAuditService auditService,
	IMapper mapper,
	IHttpContextAccessor httpContextAccessor,
	IGraphUserService graphUserService) : IAuthService
	{
		private readonly IUserRepository _userRepository = userRepository;
		private readonly ISessionRepository _sessionRepository = sessionRepository;
		private readonly IAuditService _auditService = auditService;
		private readonly IMapper _mapper = mapper;
		private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
		private readonly IGraphUserService _graphUserService = graphUserService;

		private ClaimsPrincipal? CurrentUser => _httpContextAccessor.HttpContext?.User;

		private readonly string _ipAddress = httpContextAccessor.HttpContext?.Request.Headers["X-Forwarded-For"].FirstOrDefault()
			?? httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString()
			?? string.Empty;

		public async Task<User> RegisterOrUpdateUserAsync(UserDto userDto)
		{
			try
			{
				var existingUser = await _userRepository.GetByAzureIdAsync(userDto.AzureId);
				if (existingUser != null)
				{
					UpdateUserFields(existingUser, userDto);
					await _userRepository.UpdateAsync(existingUser);
					return existingUser;
				}

				var newUser = _mapper.Map<User>(userDto);
				return await _userRepository.AddAsync(newUser);
			}
			catch (Exception ex)
			{
				await LogError("Auth", nameof(RegisterOrUpdateUserAsync), ex, userDto.AccessToken);
				throw;
			}
		}

		public async Task<int> CreateSessionAsync(SessionDto sessionDto)
		{
			try
			{
				var session = _mapper.Map<UserSession>(sessionDto);
				session.SessionStart = DateTimeHelper.GetColombiaTime();

				var createdSession = await _sessionRepository.CreateSessionAsync(session);
				await _auditService.LogUserActionAsync(sessionDto.UserId, createdSession.SessionId, _ipAddress, "Auth", "Login", "User accepted the terms and conditions and logged in", sessionDto.SessionToken);
				return createdSession.SessionId;
			}
			catch (Exception ex)
			{
				await LogError("Auth", nameof(CreateSessionAsync), ex, sessionDto.SessionToken, sessionDto.UserId);
				throw;
			}
		}

		public async Task EndSessionAsync(LogoutDto logoutDto)
		{
			var accessToken = _httpContextAccessor.HttpContext?.GetAccessToken() ?? string.Empty;
			try
			{
				var session = await _sessionRepository.GetSessionByIdAsync(logoutDto.SessionId);
				if (session == null || session.SessionEnd != null)
					return;

				await _sessionRepository.EndSessionAsync(session);

				var reasonMessage = logoutDto.Reason.ToLower() switch
				{
					"manual" => "User logged out",
					"inactivity" => "User logged out by inactivity",
					"inactive" => "User logged out because is not active",
					_ => "Unknown logout reason"
				};

				await _auditService.LogUserActionAsync(logoutDto.UserId, session.SessionId, _ipAddress, "Auth", nameof(EndSessionAsync), reasonMessage, accessToken);
			}
			catch (Exception ex)
			{
				await LogError("Auth", nameof(EndSessionAsync), ex, accessToken, logoutDto.UserId, logoutDto.SessionId);
				throw;
			}
		}

		public async Task<LoginResponseDto> LoginAsync(ClaimsPrincipal user, string deviceInfo, string graphAccessToken)
		{
			if (user.Identity is not ClaimsIdentity claims || !claims.IsAuthenticated)
				throw new UnauthorizedAccessException("User is not authenticated.");

			if (CurrentUser == null)
				throw new UnauthorizedAccessException("Could not retrieve user from context.");

			var accessToken = _httpContextAccessor.HttpContext?.GetAccessToken() ?? string.Empty;
			var userDto = await BuildUserDtoAsync(graphAccessToken, accessToken);
			var userInfo = await RegisterOrUpdateUserAsync(userDto);

			if (userInfo.UserActive == true)
			{
				var lastLogin = await GetLastLoginAsync(userInfo.UserId);
				var sessionId = await CreateSessionAsync(new SessionDto
				{
					UserId = userInfo.UserId,
					SessionToken = accessToken,
					SessionIp = _ipAddress,
					SessionDeviceInfo = deviceInfo
				});

				return BuildLoginResponse(userInfo, sessionId, lastLogin, _ipAddress, deviceInfo);
			}

			await EndSessionAsync(new LogoutDto
			{
				UserId = userInfo.UserId,
				SessionId = 0,
				Reason = "inactive"
			});

			return BuildLoginResponse(userInfo, 0, null, _ipAddress, deviceInfo);
		}

		private async Task<UserDto> BuildUserDtoAsync(string graphAccessToken, string accessToken)
		{
			var azureId = CurrentUser?.GetAzureId();
			var email = CurrentUser?.GetEmail();

			if (string.IsNullOrEmpty(azureId) || string.IsNullOrEmpty(email))
				throw new ArgumentException("Required claims are missing.");

			var graphUser = await _graphUserService.GetUserByPrincipalNameAsync(graphAccessToken, email);

			return new UserDto
			{
				AzureId = azureId,
				UserEmail = email,
				UserName = CurrentUser?.GetGivenName() ?? string.Empty,
				UserSurname = CurrentUser?.GetSurname() ?? string.Empty,
				UserJobTitle = graphUser.JobTitle,
				UserDepartment = graphUser.Department,
				UserRole = CurrentUser?.GetFirstRole() ?? string.Empty,
				UserTour = false,
				AccessToken = accessToken
			};
		}

		private async Task<DateTime?> GetLastLoginAsync(int userId)
		{
			var previousSessions = await _sessionRepository.GetActiveSessionsByUserIdAsync(userId);
			return previousSessions.OrderByDescending(s => s.SessionStart).FirstOrDefault()?.SessionStart;
		}

		private LoginResponseDto BuildLoginResponse(User userInfo, int sessionId, DateTime? lastLogin, string ip, string deviceInfo)
		{
			return new LoginResponseDto
			{
				UserId = userInfo.UserId,
				SessionId = sessionId,
				UserName = CurrentUser?.GetFullName() ?? string.Empty,
				UserMail = userInfo.UserEmail,
				UserJobTitle = userInfo.UserJobTitle,
				UserDepartment = userInfo.UserDepartment,
				LastLogin = lastLogin,
				IsActive = userInfo.UserActive,
				UserRole = userInfo.UserRole,
				UserTour = userInfo.UserTour,
				Ip = ip,
				Device = deviceInfo
			};
		}

		private static void UpdateUserFields(User user, UserDto dto)
		{
			user.UserName = dto.UserName;
			user.UserSurname = dto.UserSurname;
			user.UserEmail = dto.UserEmail;
			user.UserJobTitle = dto.UserJobTitle;
			user.UserDepartment = dto.UserDepartment;
			user.UserRole = dto.UserRole;
			user.UserTour = true;
			user.UserModificationDate = DateTimeHelper.GetColombiaTime();
		}

		private async Task LogError(string module, string method, Exception ex, string accessToken, int userId = 0, int sessionId = 0)
		{
			await _auditService.LogErrorAsync(userId, sessionId, _ipAddress, module, "Exception", method, ex.Message, ex.StackTrace ?? "", accessToken);
		}
	}
}