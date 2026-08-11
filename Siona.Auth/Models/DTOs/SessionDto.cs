namespace Siona.Auth.Models.DTOs
{
    public class SessionDto
    {
        public int UserId { get; set; }
        public string SessionToken { get; set; } = string.Empty;
		public DateTime SessionStart { get; set; }
        public string SessionIp { get; set; } = string.Empty;
		public string SessionDeviceInfo { get; set; } = string.Empty;
	} 
}
