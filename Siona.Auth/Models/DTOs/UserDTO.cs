namespace Siona.Auth.Models.DTOs
{
    public class UserDto
    {
        public string AzureId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string UserSurname { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
        public string? UserJobTitle { get; set; }
        public string? UserDepartment { get; set; }
    }
}
