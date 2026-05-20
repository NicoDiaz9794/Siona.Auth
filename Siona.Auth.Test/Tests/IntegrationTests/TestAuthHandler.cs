using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace Siona.Auth.Test.Tests.IntegrationTests
{
	public class TestAuthHandler(
		IOptionsMonitor<AuthenticationSchemeOptions> options,
		ILoggerFactory logger,
		UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
	{
		protected override Task<AuthenticateResult> HandleAuthenticateAsync()
		{
			var claims = new List<Claim>
			{
				new("name", "Test User"),
				new("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn", "test@domain.com"),
				new("http://schemas.microsoft.com/identity/claims/objectidentifier", "test-azure-id"),
				new("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname", "User"),
				new("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname", "Test"),
				new("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "Admin")
			};

			var identity = new ClaimsIdentity(claims, "Test");
			var principal = new ClaimsPrincipal(identity);
			var ticket = new AuthenticationTicket(principal, "Test");

			return Task.FromResult(AuthenticateResult.Success(ticket));
		}
	}
}
