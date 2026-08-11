using Siona.Auth.Utils;

namespace Siona.Auth.Models.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string AzureId { get; set; } = string.Empty;
		public string UserName { get; set; } = string.Empty;
		public string UserSurname { get; set; } = string.Empty;
		public string UserEmail { get; set; } = string.Empty;
		public string UserJobTitle { get; set; } = string.Empty;
		public string UserDepartment { get; set; } = string.Empty;
		public bool UserActive { get; set; } = true;
		public string UserRole { get; set; } = string.Empty;
		public bool UserTour { get; set; } = false;
		public DateTime UserCreationDate { get; set; } = DateTimeHelper.GetColombiaTime();
		public DateTime? UserModificationDate { get; set; }
        public byte[]? UserTimestamp { get; set; }
        public ICollection<UserSession> Sessions { get; set; } = [];
    }
}
