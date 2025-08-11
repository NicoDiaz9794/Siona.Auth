using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Services.Interfaces;
using System.Security.Claims;

namespace Siona.Auth.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class AuthController(IAuthService authService) : ControllerBase
	{
		private readonly IAuthService _authService = authService;

		[HttpPost("login")]
		public async Task<IActionResult> Login()
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
			var device = Request.Headers.UserAgent.ToString();

			// Puedes pasar el token de Graph a tu servicio
			var response = await _authService.LoginAsync(User, ip, device);

			return Ok(response);
		}

		[HttpPut("user")]
		public async Task<IActionResult> RegisterOrUpdateUser([FromBody] UserDto userDto)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var userId = await _authService.RegisterOrUpdateUserAsync(userDto);
			return Ok(new { userId });
		}

		[HttpPost("session")]
		public async Task<IActionResult> StartSession([FromBody] SessionDto sessionDto)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var sessionId = await _authService.CreateSessionAsync(sessionDto);
			return Ok(new { sessionId });
		}

		[HttpDelete("session")]
		public async Task<IActionResult> EndSession([FromQuery] int userId, [FromQuery] int sessionId, [FromQuery] string reason)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var logoutDto = new LogoutDto { UserId = userId, SessionId = sessionId, Reason = reason };
			await _authService.EndSessionAsync(logoutDto);
			return NoContent();
		}

		[HttpGet("user")]
		public IActionResult GetCurrentUser()
		{
			if (User.Identity is not ClaimsIdentity claimsIdentity || !claimsIdentity.IsAuthenticated)
				return Unauthorized();

			var email = claimsIdentity.FindFirst(ClaimTypes.Email)?.Value;
			var name = claimsIdentity.FindFirst(ClaimTypes.Name)?.Value;
			var azureId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			return Ok(new
			{
				AzureId = azureId,
				Name = name,
				Email = email
			});
		}
	}
}
