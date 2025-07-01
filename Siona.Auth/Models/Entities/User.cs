namespace Siona.Auth.Models.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string AzureId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string UserSurname { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
        public string? UserJobTitle { get; set; }
        public string? UserDepartment { get; set; }
        public bool UserActive { get; set; } = true;
        public DateTime UserCreationDate { get; set; } = DateTime.UtcNow;
        public DateTime? UserModificationDate { get; set; }
        public byte[]? UserTimestamp { get; set; }

        public ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();
    }
}
