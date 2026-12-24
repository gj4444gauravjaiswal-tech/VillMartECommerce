namespace MyApp.Domain.Entities
{
    public class UserEntity
    {
        public int? Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? UserProfile { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? RoleName { get; set; }
        public int? RoleId { get; set; }
        public string? DeviceToken { get; set; }
    }
}
