using AutoMapper;
using System.Security.Claims;
using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Models.Entities;
using Siona.Auth.Services.Interfaces;

namespace Siona.Auth.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IAuditService _auditService;
        private readonly IMapper _mapper;

        public AuthService(
            IUserRepository userRepository,
            ISessionRepository sessionRepository,
            IAuditService auditService,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _sessionRepository = sessionRepository;
            _auditService = auditService;
            _mapper = mapper;
        }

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
                    existingUser.UserModificationDate = DateTime.UtcNow;

                    await _userRepository.UpdateAsync(existingUser);
                    return existingUser.UserId;
                }

                var newUser = _mapper.Map<User>(userDto);
                var createdUser = await _userRepository.AddAsync(newUser);
                return createdUser.UserId;
            }
            catch (Exception ex)
            {
                await _auditService.LogErrorAsync(0, "Exception", "RegisterOrUpdateUser", ex.Message, ex.StackTrace ?? "");
                throw;
            }
        }

        public async Task<int> CreateSessionAsync(SessionDto sessionDto)
        {
            try
            {
                var session = _mapper.Map<UserSession>(sessionDto);
                session.SessionStart = DateTime.UtcNow;

                var createdSession = await _sessionRepository.CreateSessionAsync(session);
                await _auditService.LogUserActionAsync(createdSession.SessionId, "Login", "User logged in");
                return createdSession.SessionId;
            }
            catch (Exception ex)
            {
                await _auditService.LogErrorAsync(0, "Exception", "CreateSession", ex.Message, ex.StackTrace ?? "");
                throw;
            }
        }

        public async Task EndSessionAsync(LogoutDto logoutDto)
        {
            try
            {
                var session = await _sessionRepository.GetSessionByIdAsync(logoutDto.SessionId);
                if (session != null && session.SessionEnd == null)
                {
                    await _sessionRepository.EndSessionAsync(session);
                    await _auditService.LogUserActionAsync(session.SessionId, "Logout", "User logged out");
                }
            }
            catch (Exception ex)
            {
                await _auditService.LogErrorAsync(logoutDto.SessionId, "Exception", "EndSession", ex.Message, ex.StackTrace ?? "");
                throw;
            }
        }
        public async Task<LoginResponceDto> LoginAsync(ClaimsPrincipal user, string? ip, string? deviceInfo)
        {
            var claims = user.Identity as ClaimsIdentity;
            if (claims == null || !claims.IsAuthenticated)
                throw new UnauthorizedAccessException("Token inválido.");

            var azureId = claims.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = claims.FindFirst(ClaimTypes.Email)?.Value;
            var name = claims.FindFirst(ClaimTypes.Name)?.Value;

            if (string.IsNullOrEmpty(azureId) || string.IsNullOrEmpty(email))
                throw new ArgumentException("Faltan claims requeridos.");

            var userDto = new UserDto
            {
                AzureId = azureId,
                UserEmail = email,
                UserName = name?.Split(' ')[0] ?? "",
                UserSurname = name?.Split(' ').Skip(1).FirstOrDefault() ?? "",
                UserJobTitle = "",
                UserDepartment = ""
            };

            var userId = await RegisterOrUpdateUserAsync(userDto);

            // Obtener última sesión finalizada
            var previousSessions = await _sessionRepository.GetActiveSessionsByUserIdAsync(userId);
            var lastLogin = previousSessions
                .Where(s => s.SessionEnd != null)
                .OrderByDescending(s => s.SessionStart)
                .FirstOrDefault()?.SessionStart;

            var sessionDto = new SessionDto
            {
                UserId = userId,
                SessionToken = claims.FindFirst("access_token")?.Value ?? "",
                SessionIp = ip,
                SessionDeviceInfo = deviceInfo
            };

            var sessionId = await CreateSessionAsync(sessionDto);

            return new LoginResponceDto { 
                UserId = userId, 
                SessionId = sessionId, 
                Username = name?.Split(" ")[0] ?? string.Empty,
                LastLogin = lastLogin,
                Ip = ip,
                Device = deviceInfo
            };
        }

    }
}
