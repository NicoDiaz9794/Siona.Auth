namespace Siona.Auth.Models.Entities
{
    public class UserSession
    {
        public int SessionId { get; set; }
        public int UserId { get; set; }
        public string? SessionToken { get; set; }
        public DateTime SessionStart { get; set; }
        public DateTime? SessionEnd { get; set; }
        public string? SessionIp { get; set; }
        public string? SessionDeviceInfo { get; set; }
        public DateTime SessionCreationDate { get; set; } = DateTime.UtcNow;
        public byte[]? SessionTimestamp { get; set; }

        public User User { get; set; } = null!;
    }
}
