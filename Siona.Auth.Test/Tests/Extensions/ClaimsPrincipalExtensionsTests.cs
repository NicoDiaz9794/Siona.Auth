using System.Security.Claims;
using Siona.Auth.Extensions;

namespace Siona.Auth.Test.Tests.Extensions
{
	public class ClaimsPrincipalExtensionsTests
	{
		[Fact]
		public void GetMappedClaims_ReturnsAllMappedClaims()
		{
			var claims = new List<Claim>
			{
				new("aud", "api://my-api"),
				new("iss", "https://issuer"),
				new("iat", "123456"),
				new("nbf", "123456"),
				new("exp", "123999"),
				new("http://schemas.microsoft.com/claims/authnclassreference", "1"),
				new("aio", "AIO_Value"),
				new("http://schemas.microsoft.com/claims/authnmethodsreferences", "mfa"),
				new("appid", "app-id"),
				new("appidacr", "0"),
				new("http://schemas.microsoft.com/2012/01/devicecontext/claims/identifier", "device-id"),
				new(ClaimTypes.Surname, "Castañeda"),
				new(ClaimTypes.GivenName, "Bryan"),
				new("ipaddr", "192.168.1.1"),
				new("name", "Bryan C"),
				new("http://schemas.microsoft.com/identity/claims/objectidentifier", "object-id"),
				new("onprem_sid", "sid-value"),
				new("rh", "rh-value"),
				new("http://schemas.microsoft.com/identity/claims/scope", "user_impersonation"),
				new("sid", "session-id"),
				new(ClaimTypes.NameIdentifier, "name-id"),
				new("http://schemas.microsoft.com/identity/claims/tenantid", "tenant-id"),
				new("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", "bryan@domain.com"),
				new("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn", "bryan@domain.com"),
				new("uti", "uti-value"),
				new("ver", "1.0"),
				new("xms_ftd", "xms-value"),
				new(ClaimTypes.Role, "Admin"),
				new(ClaimTypes.Role, "User")
			};

			var identity = new ClaimsIdentity(claims);
			var user = new ClaimsPrincipal(identity);

			var result = user.GetMappedClaims();

			Assert.Equal("api://my-api", result["Audience"]);
			Assert.Equal("https://issuer", result["Issuer"]);
			Assert.Equal("object-id", result["ObjectId"]);
			Assert.Equal("Bryan", result["GivenName"]);
			Assert.Equal("bryan@domain.com", result["Email"]);
			Assert.Equal("bryan@domain.com", result["UPN"]);
			Assert.Equal("Admin,User", result["Roles"]);
		}

		[Fact]
		public void GetAzureId_ReturnsObjectId()
		{
			var claims = new List<Claim>
			{
				new("http://schemas.microsoft.com/identity/claims/objectidentifier", "abc-123")
			};
			var user = new ClaimsPrincipal(new ClaimsIdentity(claims));

			var result = user.GetAzureId();

			Assert.Equal("abc-123", result);
		}

		[Fact]
		public void GetEmail_ReturnsUpn()
		{
			var claims = new List<Claim>
			{
				new("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn", "user@domain.com")
			};
			var user = new ClaimsPrincipal(new ClaimsIdentity(claims));

			var result = user.GetEmail();

			Assert.Equal("user@domain.com", result);
		}

		[Fact]
		public void GetSurname_ReturnsSurname()
		{
			var claims = new List<Claim>
			{
				new(ClaimTypes.Surname, "Castañeda")
			};
			var user = new ClaimsPrincipal(new ClaimsIdentity(claims));

			var result = user.GetSurname();

			Assert.Equal("Castañeda", result);
		}

		[Fact]
		public void GetGivenName_ReturnsGivenName()
		{
			var claims = new List<Claim>
			{
				new(ClaimTypes.GivenName, "Bryan")
			};
			var user = new ClaimsPrincipal(new ClaimsIdentity(claims));

			var result = user.GetGivenName();

			Assert.Equal("Bryan", result);
		}

		[Fact]
		public void GetFullName_ReturnsNameClaim()
		{
			var claims = new List<Claim>
			{
				new("name", "Bryan C")
			};
			var user = new ClaimsPrincipal(new ClaimsIdentity(claims));

			var result = user.GetFullName();

			Assert.Equal("Bryan C", result);
		}

		[Fact]
		public void GetFirstRole_ReturnsFirstRole()
		{
			var claims = new List<Claim>
			{
				new(ClaimTypes.Role, "Admin"),
				new(ClaimTypes.Role, "User")
			};
			var user = new ClaimsPrincipal(new ClaimsIdentity(claims));

			var result = user.GetFirstRole();

			Assert.Equal("Admin", result);
		}

		[Fact]
		public void GetAzureId_ReturnsEmpty_WhenClaimMissing()
		{
			var user = new ClaimsPrincipal(new ClaimsIdentity());
			Assert.Equal(string.Empty, user.GetAzureId());
		}

		[Fact]
		public void GetEmail_ReturnsEmpty_WhenClaimMissing()
		{
			var user = new ClaimsPrincipal(new ClaimsIdentity());
			Assert.Equal(string.Empty, user.GetEmail());
		}

		[Fact]
		public void GetSurname_ReturnsEmpty_WhenClaimMissing()
		{
			var user = new ClaimsPrincipal(new ClaimsIdentity());
			Assert.Equal(string.Empty, user.GetSurname());
		}

		[Fact]
		public void GetGivenName_ReturnsEmpty_WhenClaimMissing()
		{
			var user = new ClaimsPrincipal(new ClaimsIdentity());
			Assert.Equal(string.Empty, user.GetGivenName());
		}

		[Fact]
		public void GetFullName_ReturnsEmpty_WhenClaimMissing()
		{
			var user = new ClaimsPrincipal(new ClaimsIdentity());
			Assert.Equal(string.Empty, user.GetFullName());
		}

		[Fact]
		public void GetFirstRole_ReturnsEmpty_WhenNoRoles()
		{
			var user = new ClaimsPrincipal(new ClaimsIdentity());
			Assert.Equal(string.Empty, user.GetFirstRole());
		}
	}
}