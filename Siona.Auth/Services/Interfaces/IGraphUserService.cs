using Siona.Auth.Models.DTOs;

namespace Siona.Auth.Services.Interfaces
{
	public interface IGraphUserService
	{
		Task<GraphUserDto> GetUserByPrincipalNameAsync(string accessToken, string email);
	}
}
