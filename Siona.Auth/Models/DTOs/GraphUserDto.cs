namespace Siona.Auth.Models.DTOs
{
	public class GraphUserDto
	{
		public string Id { get; set; } = string.Empty;
		public string DisplayName { get; set; } = string.Empty;
		public string GivenName { get; set; } = string.Empty;
		public string Surname { get; set; } = string.Empty;
		public string Mail { get; set; } = string.Empty;
		public string UserPrincipalName { get; set; } = string.Empty;
		public string JobTitle { get; set; } = string.Empty;
		public string Department { get; set; } = string.Empty;
		public string MobilePhone { get; set; } = string.Empty;
		public string OfficeLocation { get; set; } = string.Empty;
	}
}
