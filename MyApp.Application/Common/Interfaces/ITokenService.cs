namespace MyApp.Application.Common.Interfaces
{
    public interface ITokenService
    {
        /// <summary>Creates a signed JWT access token and tells when it expires (UTC).</summary>
        (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(int userId, string email, string fullName, string role);

        /// <summary>
        /// Creates a long random URL-safe string.
        /// Used for refresh tokens and password-reset tokens.
        /// </summary>
        string GenerateSecureToken();

        /// <summary>SHA-256 of a token as 64 lowercase hex characters. This is what goes into the DB.</summary>
        string HashToken(string token);
    }
}