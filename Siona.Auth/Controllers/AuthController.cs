using FluentValidation;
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
	public class AuthController(
		IAuthService authService,
		IValidator<UserDto> userValidator,
		IValidator<SessionDto> sessionValidator,
		IValidator<LogoutDto> logoutValidator) : ControllerBase
	{
		private readonly IAuthService _authService = authService;
		private readonly IValidator<UserDto> _userValidator = userValidator;
		private readonly IValidator<SessionDto> _sessionValidator = sessionValidator;
		private readonly IValidator<LogoutDto> _logoutValidator = logoutValidator;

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
			var validation = await _userValidator.ValidateAsync(userDto);
			if (!validation.IsValid)
				return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

			var user = await _authService.RegisterOrUpdateUserAsync(userDto);
			return Ok(new { userId = user.UserId });
		}

		[HttpPost("session")]
		[ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<IActionResult> StartSession([FromBody] SessionDto sessionDto)
		{
			var validation = await _sessionValidator.ValidateAsync(sessionDto);
			if (!validation.IsValid)
				return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

			var sessionId = await _authService.CreateSessionAsync(sessionDto);
			return Ok(new { sessionId });
		}

		[HttpDelete("session")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<IActionResult> EndSession([FromBody] LogoutDto logoutDto)
		{
			var validation = await _logoutValidator.ValidateAsync(logoutDto);
			if (!validation.IsValid)
				return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

			await _authService.EndSessionAsync(logoutDto);
			return NoContent();
		}
	}
}