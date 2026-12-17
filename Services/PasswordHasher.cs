using System;
using System.Security.Cryptography;

namespace LibraryManagementSystem.Services
{
    public static class PasswordHasher
    {
        private const int Iterations = 120000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string Hash(string password)
        {
            if (password == null) throw new ArgumentNullException("password");
            byte[] salt = new byte[SaltSize];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
            byte[] hash = Derive(password, salt, Iterations);
            return "PBKDF2-SHA256$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string encodedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(encodedHash)) return false;
            string[] parts = encodedHash.Split('$');
            if (parts.Length != 4 || parts[0] != "PBKDF2-SHA256") return false;
            int iterations;
            byte[] salt;
            byte[] expected;
            try
            {
                if (!int.TryParse(parts[1], out iterations) || iterations < 10000) return false;
                salt = Convert.FromBase64String(parts[2]);
                expected = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException) { return false; }
            byte[] actual = Derive(password, salt, iterations);
            return FixedTimeEquals(actual, expected);
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (var derivation = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return derivation.GetBytes(HashSize);
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != right.Length) return false;
            int difference = 0;
            for (int i = 0; i < left.Length; i++) difference |= left[i] ^ right[i];
            return difference == 0;
        }
    }
}
