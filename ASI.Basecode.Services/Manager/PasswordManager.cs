using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ASI.Basecode.Services.Manager
{
    /// <summary>
    /// Password Manager
    /// </summary>
    public class PasswordManager
    {
        /// <summary>
        /// Hashes the password using BCrypt.
        /// </summary>
        /// <param name="password">The password.</param>
        /// <returns>Hashed password</returns>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Verifies the password using BCrypt.
        /// </summary>
        /// <param name="password">The plain text password.</param>
        /// <param name="hash">The BCrypt hash.</param>
        /// <returns>True if password matches the hash, false otherwise.</returns>
        public static bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
