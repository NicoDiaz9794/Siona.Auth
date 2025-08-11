using System.Security.Claims;
using Siona.Auth.Extensions;
using Xunit;

namespace Siona.Auth.Tests.Extensions
{
    public class ClaimsPrincipalExtensionsTests
    {
        [Fact]
        public void GetMappedClaims_ReturnsAllMappedClaims()
        {
            var claims = new List<Claim>
            {
                new Claim("aud", "api://my-api"),
                new Claim("iss", "https://issuer"),
                new Claim("iat", "123456"),
                new Claim("nbf", "123456"),
                new Claim("exp", "123999"),
                new Claim("http://schemas.microsoft.com/claims/authnclassreference", "1"),
                new Claim("aio", "AIO_Value"),
                new Claim("http://schemas.microsoft.com/claims/authnmethodsreferences", "mfa"),
                new Claim("appid", "app-id"),
                new Claim("appidacr", "0"),
                new Claim("http://schemas.microsoft.com/2012/01/devicecontext/claims/identifier", "device-id"),
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname", "Castañeda"),
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname", "Bryan"),
                new Claim("ipaddr", "192.168.1.1"),
                new Claim("name", "Bryan C"),
                new Claim("http://schemas.microsoft.com/identity/claims/objectidentifier", "object-id"),
                new Claim("onprem_sid", "sid-value"),
                new Claim("rh", "rh-value"),
                new Claim("http://schemas.microsoft.com/identity/claims/scope", "user_impersonation"),
                new Claim("sid", "session-id"),
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", "name-id"),
                new Claim("http://schemas.microsoft.com/identity/claims/tenantid", "tenant-id"),
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", "bryan@domain.com"),
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn", "bryan@domain.com"),
                new Claim("uti", "uti-value"),
                new Claim("ver", "1.0"),
                new Claim("xms_ftd", "xms-value")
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
        }

        [Fact]
        public void GetAzureId_ReturnsObjectId()
        {
            var claims = new List<Claim>
            {
                new Claim("http://schemas.microsoft.com/identity/claims/objectidentifier", "abc-123")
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
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn", "user@domain.com")
            };
            var user = new ClaimsPrincipal(new ClaimsIdentity(claims));

            var result = user.GetEmail();

            Assert.Equal("user@domain.com", result);
        }

        [Fact]
        public void GetName_ReturnsNameClaim()
        {
            var claims = new List<Claim>
            {
                new Claim("name", "Bryan C")
            };
            var user = new ClaimsPrincipal(new ClaimsIdentity(claims));

            var result = user.GetFullName();

            Assert.Equal("Bryan C", result);
        }
    }
}
