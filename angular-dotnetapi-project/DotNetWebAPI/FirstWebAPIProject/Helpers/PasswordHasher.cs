using System;
using System.Security.Cryptography;

namespace FirstWebAPIProject
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;       // 128 bits
        private const int HashSize = 32;       // 256 bits
        private const int Iterations = 100_000;

        public static string HashPassword(string password)
        {
            // Generate a cryptographically secure random salt
            byte[] salt = new byte[SaltSize];
            RandomNumberGenerator.Fill(salt);

            // Generate password hash using PBKDF2
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            // Store salt + hash together
            byte[] hashBytes = new byte[SaltSize + HashSize];

            Array.Copy(salt, 0, hashBytes, 0, SaltSize);
            Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

            return Convert.ToBase64String(hashBytes);
        }

        public static bool VerifyPassword(string password, string base64Hash)
        {
            try
            {
                byte[] hashBytes = Convert.FromBase64String(base64Hash);

                // Make sure the stored value is large enough
                if (hashBytes.Length != SaltSize + HashSize)
                    return false;

                // Extract salt
                byte[] salt = new byte[SaltSize];
                Array.Copy(hashBytes, 0, salt, 0, SaltSize);

                // Generate hash using the same parameters
                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    HashSize);

                // Extract stored hash
                byte[] storedHash = new byte[HashSize];
                Array.Copy(hashBytes, SaltSize, storedHash, 0, HashSize);

                // Constant-time comparison
                return CryptographicOperations.FixedTimeEquals(
                    hash,
                    storedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
