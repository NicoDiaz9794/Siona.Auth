namespace Siona.Auth.Models.DTOs
{
    public class UserDto
    {
        public string AzureId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
		public string UserSurname { get; set; } = string.Empty;
		public string UserEmail { get; set; } = string.Empty;
		public string UserJobTitle { get; set; } = string.Empty;
		public string UserDepartment { get; set; } = string.Empty;
		public string UserRole { get; set; } = string.Empty;
		public bool UserTour { get; set; } = false;
		public string AccessToken { get; set; } = string.Empty;

	}
}
