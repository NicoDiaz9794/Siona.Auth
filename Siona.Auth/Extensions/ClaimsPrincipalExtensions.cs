using System.Security.Claims;

namespace Siona.Auth.Extensions
{
	public static class ClaimsPrincipalExtensions
	{
		public static Dictionary<string, string> GetMappedClaims(this ClaimsPrincipal user)
		{
			var claims = new Dictionary<string, string>
			{
				["Audience"] = user.FindFirst("aud")?.Value ?? string.Empty,
				["Issuer"] = user.FindFirst("iss")?.Value ?? string.Empty,
				["IssuedAt"] = user.FindFirst("iat")?.Value ?? string.Empty,
				["NotBefore"] = user.FindFirst("nbf")?.Value ?? string.Empty,
				["Expiration"] = user.FindFirst("exp")?.Value ?? string.Empty,
				["AuthnClassReference"] = user.FindFirst("http://schemas.microsoft.com/claims/authnclassreference")?.Value ?? string.Empty,
				["AIO"] = user.FindFirst("aio")?.Value ?? string.Empty,
				["AuthnMethodsReferences"] = user.FindFirst("http://schemas.microsoft.com/claims/authnmethodsreferences")?.Value ?? string.Empty,
				["AppId"] = user.FindFirst("appid")?.Value ?? string.Empty,
				["AppIdACR"] = user.FindFirst("appidacr")?.Value ?? string.Empty,
				["DeviceId"] = user.FindFirst("http://schemas.microsoft.com/2012/01/devicecontext/claims/identifier")?.Value ?? string.Empty,
				["Surname"] = user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname")?.Value ?? string.Empty,
				["GivenName"] = user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname")?.Value ?? string.Empty,
				["IpAddress"] = user.FindFirst("ipaddr")?.Value ?? string.Empty,
				["DisplayName"] = user.FindFirst("name")?.Value ?? string.Empty,
				["ObjectId"] = user.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value ?? string.Empty,
				["OnPremSID"] = user.FindFirst("onprem_sid")?.Value ?? string.Empty,
				["RefreshTokenHash"] = user.FindFirst("rh")?.Value ?? string.Empty,
				["Scope"] = user.FindFirst("http://schemas.microsoft.com/identity/claims/scope")?.Value ?? string.Empty,
				["SessionId"] = user.FindFirst("sid")?.Value ?? string.Empty,
				["NameIdentifier"] = user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? string.Empty,
				["TenantId"] = user.FindFirst("http://schemas.microsoft.com/identity/claims/tenantid")?.Value ?? string.Empty,
				["Email"] = user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? string.Empty,
				["UPN"] = user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn")?.Value ?? string.Empty,
				["UTI"] = user.FindFirst("uti")?.Value ?? string.Empty,
				["TokenVersion"] = user.FindFirst("ver")?.Value ?? string.Empty,
				["XmsFtd"] = user.FindFirst("xms_ftd")?.Value ?? string.Empty,
				["Roles"] = string.Join(",", user.FindAll("http://schemas.microsoft.com/ws/2008/06/identity/claims/role").Select(r => r.Value))
			};

			return claims;
		}

		public static string GetAzureId(this ClaimsPrincipal user) =>
			user.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value ?? string.Empty;

		public static string GetEmail(this ClaimsPrincipal user) =>
			user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn")?.Value ?? string.Empty;

		public static string GetSurname(this ClaimsPrincipal user) =>
			user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname")?.Value ?? string.Empty;

		public static string GetGivenName(this ClaimsPrincipal user) =>
		   user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname")?.Value ?? string.Empty;

		public static string GetFullName(this ClaimsPrincipal user) =>
		   user.FindFirst("name")?.Value ?? string.Empty;

		public static string GetFirstRole(this ClaimsPrincipal user) =>
			user.FindAll("http://schemas.microsoft.com/ws/2008/06/identity/claims/role").Select(r => r.Value).FirstOrDefault() ?? string.Empty;

	}
}
