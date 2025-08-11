namespace Siona.Auth.Models.DTOs
{
    public class LogoutDto
    {
		public int UserId { get; set; }
		public int SessionId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
