using AutoMapper;
using Newtonsoft.Json;
using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Extensions;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Models.Entities;
using Siona.Auth.Services.Interfaces;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Siona.Auth.Services.Implementations
{
	public class AuthService(
		IUserRepository userRepository,
		ISessionRepository sessionRepository,
		IAuditService auditService,
		IMapper mapper,
		IHttpContextAccessor httpContextAccessor,
		IConfiguration configuration) : IAuthService
	{
		private readonly IUserRepository _userRepository = userRepository;
		private readonly ISessionRepository _sessionRepository = sessionRepository;
		private readonly IAuditService _auditService = auditService;
		private readonly IMapper _mapper = mapper;
		private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
		private readonly IConfiguration _configuration = configuration;


		private ClaimsPrincipal? CurrentUser => _httpContextAccessor.HttpContext?.User;

		public async Task<int> RegisterOrUpdateUserAsync(UserDto userDto)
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
					existingUser.UserModificationDate = DateTime.Now;

					await _userRepository.UpdateAsync(existingUser);
					return existingUser.UserId;
				}

				var newUser = _mapper.Map<User>(userDto);
				var createdUser = await _userRepository.AddAsync(newUser);
				return createdUser.UserId;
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
				session.SessionStart = DateTime.Now;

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

		public async Task<LoginResponceDto> LoginAsync(ClaimsPrincipal user, string? ip, string deviceInfo)
		{
			if (user.Identity is not ClaimsIdentity claims || !claims.IsAuthenticated)
				throw new UnauthorizedAccessException("Token inválido.");

			if (CurrentUser == null)
				throw new UnauthorizedAccessException("No se pudo obtener el usuario del contexto.");

			var azureId = CurrentUser.GetAzureId();
			var name = CurrentUser.GetFullName();
			var email = CurrentUser.GetEmail();
			var surname = CurrentUser.GetSurname() ?? string.Empty;
			var givenName = CurrentUser.GetGivenName() ?? string.Empty;
			var authorizationHeader = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
			string accessToken = authorizationHeader?.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase) ?? string.Empty;

			if (string.IsNullOrEmpty(azureId) || string.IsNullOrEmpty(email))
				throw new ArgumentException("Faltan claims requeridos.");

			var userDto = new UserDto
			{
				AzureId = azureId,
				UserEmail = email,
				UserName = givenName,
				UserSurname = surname,
				UserJobTitle =  "",
				UserDepartment = "",
				AccessToken = accessToken,
			};

			var userId = await RegisterOrUpdateUserAsync(userDto);

			var previousSessions = await _sessionRepository.GetActiveSessionsByUserIdAsync(userId);
			var lastLogin = previousSessions
					.OrderByDescending(s => s.SessionStart)
					.FirstOrDefault()?.SessionStart;

			var sessionDto = new SessionDto
			{
				UserId = userId,
				SessionToken = accessToken,
				SessionIp = ip ?? "",
				SessionDeviceInfo = deviceInfo,
			};

			var sessionId = await CreateSessionAsync(sessionDto);

			return new LoginResponceDto
			{
				UserId = userId,
				SessionId = sessionId,
				UserName = name,
				UserMail = email,
				LastLogin = lastLogin,
				Ip = ip ?? "",
				Device = deviceInfo
			};
		}
	}
}
