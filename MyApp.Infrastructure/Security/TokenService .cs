using System.Buffers.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;

namespace MyApp.Infrastructure.Security
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _settings;

        public TokenService(IOptions<JwtSettings> options)
        {
            _settings = options.Value;

            // HS256 needs a key of at least 256 bits = 32 characters.
            if (string.IsNullOrWhiteSpace(_settings.SecretKey) || _settings.SecretKey.Length < 32)
                throw new InvalidOperationException("JwtSettings:SecretKey is missing or shorter than 32 characters.");
        }

        public (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(
            int userId, string email, string fullName, string role)
        {
            // Claims = facts about the user that are written inside the token.
            var claims = new List<Claim>
            {
                new Claim("sub", userId.ToString()),
                new Claim("email", email),
                new Claim("name", fullName),
                new Claim("role", role),
                new Claim("jti", Guid.NewGuid().ToString())   // unique id of this token
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            DateTime now = DateTime.UtcNow;
            DateTime expires = now.AddMinutes(_settings.AccessTokenMinutes);

            var jwt = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                notBefore: now,
                expires: expires,
                signingCredentials: credentials);

            string token = new JwtSecurityTokenHandler().WriteToken(jwt);

            return (token, expires);
        }

        public string GenerateSecureToken()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(64);   // 64 random bytes
            return Base64Url.EncodeToString(bytes);              // safe to use inside a URL
        }

        public string HashToken(string token)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(hash).ToLowerInvariant(); // 64 characters
        }
    }
}