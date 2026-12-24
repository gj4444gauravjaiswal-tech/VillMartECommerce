namespace MyApp.Application.Features.Auth.Dtos
{
    /// <summary>Row returned by sp_ManageAuth getUserByEmail / getUserById (read by Dapper).</summary>
    public class AuthUserDto
    {
        public int Id { get; set; }
        public Guid PublicId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? UserProfile { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public DateTime? LockoutEnd { get; set; }
        public int? ShopkeeperId { get; set; }
        public Guid? ShopkeeperPublicId { get; set; }
        public string? ShopkeeperApprovalStatus { get; set; }
    }
}
