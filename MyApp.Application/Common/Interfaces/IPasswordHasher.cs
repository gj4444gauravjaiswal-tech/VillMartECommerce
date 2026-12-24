namespace MyApp.Application.Common.Interfaces
{
    public interface IPasswordHasher
    {
        /// <summary>Turns a plain password into a salted hash string that is safe to store.</summary>
        string Hash(string password);

        /// <summary>Checks a plain password against a hash that was made by Hash().</summary>
        bool Verify(string password, string storedHash);
    }
}