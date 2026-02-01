using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace sales_buy
{
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            // Salt ثابت خاص بتطبيقك (غيّره باسمك/مشروعك)
            string salt = "KENZY_SYSTEM_2026";
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password + salt);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public static bool Verify(string inputPassword, string storedHash)
        {
            return Hash(inputPassword) == storedHash;
        }

    }
}
