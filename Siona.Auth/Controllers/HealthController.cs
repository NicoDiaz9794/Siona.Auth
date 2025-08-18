using Microsoft.AspNetCore.Mvc;

namespace Siona.Auth.Controllers
{
	[ApiController]
	[Route("health")]
	public class HealthController : ControllerBase
	{
		[HttpGet]
		public IActionResult Get() => Ok("Healthy");
	}
}
