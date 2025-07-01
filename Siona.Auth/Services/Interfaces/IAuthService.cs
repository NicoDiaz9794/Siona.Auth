using System.Security.Claims;
using Siona.Auth.Models.DTOs;

namespace Siona.Auth.Services.Interfaces
{
    public interface IAuthService
    {
        Task<int> RegisterOrUpdateUserAsync(UserDto userDto);
        Task<int> CreateSessionAsync(SessionDto sessionDto);
        Task EndSessionAsync(LogoutDto logoutDto);
        Task<LoginResponceDto> LoginAsync(ClaimsPrincipal user, string? ip, string? deviceInfo);
    }
}
