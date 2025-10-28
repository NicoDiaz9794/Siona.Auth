using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Services.Interfaces;
using Siona.Auth.Models.Request;

namespace Siona.Auth.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class AuthController(IAuthService authService) : ControllerBase
	{
		private readonly IAuthService _authService = authService;

		[HttpPost("login")]
		[ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<IActionResult> Login([FromBody] LoginRequest request)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var device = Request.Headers.UserAgent.ToString();
			var response = await _authService.LoginAsync(User, device, request.GraphAccessToken);
			return Ok(response);
		}

		[HttpPut("user")]
		[ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<IActionResult> RegisterOrUpdateUser([FromBody] UserDto userDto)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var user = await _authService.RegisterOrUpdateUserAsync(userDto);
			return Ok(new { userId = user.UserId });
		}

		[HttpPost("session")]
		[ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<IActionResult> StartSession([FromBody] SessionDto sessionDto)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var sessionId = await _authService.CreateSessionAsync(sessionDto);
			return Ok(new { sessionId });
		}

		[HttpDelete("session")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<IActionResult> EndSession([FromQuery] int userId, [FromQuery] int sessionId, [FromQuery] string reason)
		{
			if (userId <= 0 || sessionId <= 0 || string.IsNullOrWhiteSpace(reason))
				return BadRequest("Invalid logout parameters.");

			var logoutDto = new LogoutDto { UserId = userId, SessionId = sessionId, Reason = reason };
			await _authService.EndSessionAsync(logoutDto);
			return NoContent();
		}
	}
}