using Siona.Auth.Utils;

namespace Siona.Auth.Models.Entities
{
    public class UserSession
    {
        public int SessionId { get; set; }
        public int UserId { get; set; }
        public string SessionToken { get; set; } = string.Empty;
		public DateTime SessionStart { get; set; }
        public DateTime? SessionEnd { get; set; }
        public string SessionIp { get; set; } = string.Empty;
        public string SessionDeviceInfo { get; set; } = string.Empty;
        public DateTime SessionCreationDate { get; set; } = DateTimeHelper.GetColombiaTime();
		public byte[]? SessionTimestamp { get; set; }
        public User User { get; set; } = null!;
    }
}
