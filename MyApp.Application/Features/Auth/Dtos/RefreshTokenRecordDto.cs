namespace MyApp.Application.Features.Auth.Dtos
{
    /// <summary>Row returned by sp_ManageAuth getRefreshToken (read by Dapper).</summary>
    public class RefreshTokenRecordDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }     // UTC
        public DateTime? RevokedAt { get; set; }    // UTC, null = still active
        public string? ReplacedByTokenHash { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
    }
}