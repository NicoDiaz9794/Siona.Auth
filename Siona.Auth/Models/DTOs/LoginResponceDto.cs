namespace Siona.Auth.Models.DTOs
{
    public class LoginResponceDto
    {
        public int UserId { get; set; }
        public int SessionId { get; set; }
        public string UserName { get; set; } = string.Empty;
		public string UserMail { get; set; } = string.Empty;
		public DateTime? LastLogin { get; set; }
        public string Ip { get; set; } = string.Empty;
		public string Device { get; set; } = string.Empty;
	}
}
