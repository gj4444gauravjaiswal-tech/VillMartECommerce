using System.Security.Cryptography;
using MyApp.Application.Common.Interfaces;

namespace MyApp.Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        private const int SaltSize = 16;        // 16 bytes = 128 bit salt
        private const int HashSize = 32;        // 32 bytes = 256 bit hash
        private const int Iterations = 600_000; // how many times the hashing is repeated

        public string Hash(string password)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(password);
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password,salt,Iterations,HashAlgorithmName.SHA256,HashSize);

            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public bool Verify(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
                return false;

            string[] parts = storedHash.Split('.');
            if (parts.Length != 3)
                return false;

            if (!int.TryParse(parts[0], out int iterations) || iterations <= 0)
                return false;

            byte[] salt;
            byte[] expectedHash;

            try
            {
                salt = Convert.FromBase64String(parts[1]);
                expectedHash = Convert.FromBase64String(parts[2]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password,salt,iterations,HashAlgorithmName.SHA256,expectedHash.Length);

            // Compares every byte, always taking the same time (prevents timing attacks).
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
    }
}