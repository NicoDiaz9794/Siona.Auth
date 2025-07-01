namespace Siona.Auth.Models.DTOs
{
    public class LoginResponceDto
    {
        public int UserId { get; set; }
        public int SessionId { get; set; }
        public string? Username { get; set; }
        public DateTime? LastLogin { get; set; }
        public string? Ip { get; set; }
        public string? Device { get; set; }
    }
}
