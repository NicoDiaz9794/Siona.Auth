namespace Siona.Auth.Models.DTOs
{
    public class SessionDto
    {
        public int UserId { get; set; }
        public string? SessionToken { get; set; }
        public DateTime SessionStart { get; set; }
        public string? SessionIp { get; set; }
        public string? SessionDeviceInfo { get; set; }
    }
}
