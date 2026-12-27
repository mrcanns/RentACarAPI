using System.Security.Cryptography;

namespace RentACarAPI.Helpers
{
    public interface IPasswordHasher
    {
        byte[] GenerateSalt();
        string Hash(string password, byte[] salt);
        bool Verify(string password, string storedHash, string storedSalt);
    }

    public class PasswordHasher : IPasswordHasher
    {
        private const int SaltSize = 16; // 128 bit
        private const int HashSize = 32; // 256 bit
        private const int Iterations = 100_000;
        private static readonly HashAlgorithmName HashAlgorithm = HashAlgorithmName.SHA256;

        public byte[] GenerateSalt()
        {
            return RandomNumberGenerator.GetBytes(SaltSize);
        }

        public string Hash(string password, byte[] salt)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithm,
                HashSize);

            return Convert.ToBase64String(hash);
        }

        public bool Verify(string password, string storedHash, string storedSalt)
        {
            byte[] saltBytes = Convert.FromBase64String(storedSalt);
            byte[] storedHashBytes = Convert.FromBase64String(storedHash);

            string computedHash = Hash(password, saltBytes);
            byte[] computedHashBytes = Convert.FromBase64String(computedHash);

            return CryptographicOperations.FixedTimeEquals(storedHashBytes, computedHashBytes);
        }
    }
}
