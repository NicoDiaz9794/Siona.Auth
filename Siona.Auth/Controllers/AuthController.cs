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
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // 🔐 Nuevo endpoint combinado
        [HttpPost("login")]
        public async Task<IActionResult> Login()
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var device = Request.Headers["User-Agent"].ToString();
            var response = await _authService.LoginAsync(User, ip, device);

            return Ok(response);
        }

        // 🧾 Registro o actualización de usuario (útil para otros flujos)
        [HttpPost("register-or-update")]
        public async Task<IActionResult> RegisterOrUpdateUser([FromBody] UserDto userDto)
        {
            var userId = await _authService.RegisterOrUpdateUserAsync(userDto);
            return Ok(new { userId });
        }

        // 🟢 Iniciar sesión (si se quiere usar por separado)
        [HttpPost("start-session")]
        public async Task<IActionResult> StartSession([FromBody] SessionDto sessionDto)
        {
            var sessionId = await _authService.CreateSessionAsync(sessionDto);
            return Ok(new { sessionId });
        }

        // 🔴 Finalizar sesión
        [HttpPost("end-session")]
        public async Task<IActionResult> EndSession([FromBody] LogoutDto logoutDto)
        {
            await _authService.EndSessionAsync(logoutDto);
            return NoContent();
        }

        // 👤 Obtener información del usuario autenticado
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            var claimsIdentity = User.Identity as ClaimsIdentity;
            if (claimsIdentity == null || !claimsIdentity.IsAuthenticated)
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
