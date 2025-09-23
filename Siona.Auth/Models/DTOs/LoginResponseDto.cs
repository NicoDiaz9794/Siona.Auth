namespace Siona.Auth.Models.DTOs
{
    public class LoginResponseDto
    {
        public int UserId { get; set; }
        public int SessionId { get; set; }
        public string UserName { get; set; } = string.Empty;
		public string UserMail { get; set; } = string.Empty;
		public string UserJobTitle { get; set; } = string.Empty;
		public string UserDepartment { get; set; } = string.Empty;
		public DateTime? LastLogin { get; set; }
        public bool IsActive { get; set; }
        public string Ip { get; set; } = string.Empty;
		public string UserRole { get; set; } = string.Empty;
		public bool UserTour { get; set; }
		public string Device { get; set; } = string.Empty;
	}
}
