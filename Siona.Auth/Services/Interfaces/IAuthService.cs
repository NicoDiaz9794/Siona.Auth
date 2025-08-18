using System.Security.Claims;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Models.Entities;

namespace Siona.Auth.Services.Interfaces
{
	public interface IAuthService
	{
		Task<User> RegisterOrUpdateUserAsync(UserDto userDto);
		Task<int> CreateSessionAsync(SessionDto sessionDto);
		Task EndSessionAsync(LogoutDto logoutDto);
		Task<LoginResponseDto> LoginAsync(ClaimsPrincipal user, string? ip, string deviceInfo, string graphAccessToken);
	}
}
