using AutoMapper;
using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Extensions;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Models.Entities;
using Siona.Auth.Services.Interfaces;
using Siona.Auth.Utils;
using System.Data;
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

		public async Task<User> RegisterOrUpdateUserAsync(UserDto userDto)
		{
			try
			{
				var existingUser = await _userRepository.GetByAzureIdAsync(userDto.AzureId);
				if (existingUser != null)
				{
					existingUser.UserName = userDto.UserName;
					existingUser.UserSurname = userDto.UserSurname;
					existingUser.UserEmail = userDto.UserEmail;
					existingUser.UserJobTitle = userDto.UserJobTitle;
					existingUser.UserDepartment = userDto.UserDepartment;
					existingUser.UserRole = userDto.UserRole;
					existingUser.UserTour = true;
					existingUser.UserModificationDate = DateTimeHelper.GetColombiaTime();

					await _userRepository.UpdateAsync(existingUser);
					return existingUser;
				}

				var newUser = _mapper.Map<User>(userDto);
				var createdUser = await _userRepository.AddAsync(newUser);
				return createdUser;
			}
			catch (Exception ex)
			{
				await _auditService.LogErrorAsync(0, 0, "Exception", "RegisterOrUpdateUser", ex.Message, ex.StackTrace ?? "", userDto.AccessToken);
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
				await _auditService.LogUserActionAsync(sessionDto.UserId, createdSession.SessionId, "Login", "User accepted the terms and conditions and logged in", sessionDto.SessionToken);
				return createdSession.SessionId;
			}
			catch (Exception ex)
			{
				await _auditService.LogErrorAsync(sessionDto.UserId, 0, "Exception", "CreateSession", ex.Message, ex.StackTrace ?? "", sessionDto.SessionToken);
				throw;
			}
		}

		public async Task EndSessionAsync(LogoutDto logoutDto)
		{
			string accessToken = _httpContextAccessor.HttpContext?.GetAccessToken() ?? string.Empty;
			try
			{
				var session = await _sessionRepository.GetSessionByIdAsync(logoutDto.SessionId);

				if (session == null || session.SessionEnd != null)
				{
					return;
				}

				await _sessionRepository.EndSessionAsync(session);

				var reasonMessage = logoutDto.Reason switch
				{
					"manual" => "User logged out",
					"inactivity" => "User logged out by inactivity",
					"inactive" => "User logged out because is not active",
					_ => "Unknown logout reason"
				};

				await _auditService.LogUserActionAsync(
					logoutDto.UserId,
					session.SessionId,
					"Logout",
					reasonMessage,
					accessToken
				);
			}
			catch (Exception ex)
			{
				await _auditService.LogErrorAsync(
					logoutDto.UserId,
					logoutDto.SessionId,
					"Exception",
					"EndSession",
					ex.Message,
					ex.StackTrace ?? string.Empty,
					accessToken
				);

				throw;
			}
		}

		public async Task<LoginResponseDto> LoginAsync(ClaimsPrincipal user, string? ip, string deviceInfo, string graphAccessToken)
		{
			if (user.Identity is not ClaimsIdentity claims || !claims.IsAuthenticated)
				throw new UnauthorizedAccessException("User is not authenticated.");

			if (CurrentUser == null)
				throw new UnauthorizedAccessException("Could not retrieve user from context.");

			var accessToken = GetAccessTokenFromHeader();
			var userDto = await BuildUserDtoAsync(graphAccessToken, accessToken);

			var userInfo = await RegisterOrUpdateUserAsync(userDto);

			if (userInfo.UserActive == true)
			{
				var lastLogin = await GetLastLoginAsync(userInfo.UserId);
				var sessionId = await CreateSessionAsync(new SessionDto
				{
					UserId = userInfo.UserId,
					SessionToken = accessToken,
					SessionIp = ip ?? "",
					SessionDeviceInfo = deviceInfo
				});

				return BuildLoginResponse(userInfo, sessionId, lastLogin, ip, deviceInfo);
			}
			else
			{
				await EndSessionAsync(new LogoutDto
				{
					UserId = userInfo.UserId,
					SessionId = 0,
					Reason = "inactive"
				});

				return BuildLoginResponse(userInfo, 0, null, ip, deviceInfo);
			}
		}

		private string GetAccessTokenFromHeader()
		{
			var authorizationHeader = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
			return authorizationHeader?.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase) ?? string.Empty;
		}

		private async Task<UserDto> BuildUserDtoAsync(string graphAccessToken, string accessToken)
		{
			var azureId = CurrentUser?.GetAzureId();
			var email = CurrentUser?.GetEmail();
			var givenName = CurrentUser?.GetGivenName() ?? string.Empty;
			var surname = CurrentUser?.GetSurname() ?? string.Empty;
			var rol = CurrentUser?.GetFirstRole() ?? string.Empty;

			if (string.IsNullOrEmpty(azureId) || string.IsNullOrEmpty(email))
				throw new ArgumentException("Required claims are missing.");

			var graphUser = await _graphUserService.GetUserByPrincipalNameAsync(graphAccessToken, email);

			return new UserDto
			{
				AzureId = azureId,
				UserEmail = email,
				UserName = givenName,
				UserSurname = surname,
				UserJobTitle = graphUser.JobTitle,
				UserDepartment = graphUser.Department,
				UserRole = rol,
				UserTour = false,
				AccessToken = accessToken
			};
		}

		private async Task<DateTime?> GetLastLoginAsync(int userId)
		{
			var previousSessions = await _sessionRepository.GetActiveSessionsByUserIdAsync(userId);
			return previousSessions.OrderByDescending(s => s.SessionStart).FirstOrDefault()?.SessionStart;
		}

		private LoginResponseDto BuildLoginResponse(User userInfo, int sessionId, DateTime? lastLogin, string? ip, string deviceInfo)
		{
			return new LoginResponseDto
			{
				UserId = userInfo.UserId,
				SessionId = sessionId,
				UserName = CurrentUser.GetFullName(),
				UserMail = userInfo.UserEmail,
				UserJobTitle = userInfo.UserJobTitle,
				UserDepartment = userInfo.UserDepartment,
				LastLogin = lastLogin,
				IsActive = userInfo.UserActive,
				UserRole = userInfo.UserRole,
				UserTour = userInfo.UserTour,
				Ip = ip ?? "",
				Device = deviceInfo
			};
		}
	}
}
