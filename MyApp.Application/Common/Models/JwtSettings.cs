namespace MyApp.Application.Common.Models
{
    /// <summary>
    /// Mirrors the "JwtSettings" section of appsettings.json.
    /// </summary>
    public class JwtSettings
    {
        public const string SectionName = "JwtSettings";

        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;

        public int AccessTokenMinutes { get; set; } = 15;
        public int RefreshTokenDays { get; set; } = 7;
        public int PasswordResetMinutes { get; set; } = 15;
    }
}