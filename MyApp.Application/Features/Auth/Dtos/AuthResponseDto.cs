namespace MyApp.Application.Features.Auth.Dtos
{
    /// <summary>What the client receives after a successful login or token refresh.</summary>
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public DateTime AccessTokenExpiresAt { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        public AuthUserInfoDto User { get; set; } = new();
    }

    public class AuthUserInfoDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? UserProfile { get; set; }
        public string Role { get; set; } = string.Empty;
        public int? ShopkeeperId { get; set; }
        public Guid? ShopkeeperPublicId { get; set; }
        public string? ShopkeeperApprovalStatus { get; set; }
    }

    public class UpdateProfileDto
    {
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
    }
}
