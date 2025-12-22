using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace sales_buy
{
    public static class JwtSigner
    {
        public static string Sign(string payloadJson, string secretKey)
        {
            string header = Base64UrlEncode("{\"alg\":\"HS256\",\"typ\":\"JWT\"}");
            string payload = Base64UrlEncode(payloadJson);
            string message = $"{header}.{payload}";

            string signature = ComputeHmacSha256(message, secretKey);
            return $"{message}.{signature}";
        }

        private static string ComputeHmacSha256(string message, string secret)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secret);
            var messageBytes = Encoding.UTF8.GetBytes(message);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                var hash = hmac.ComputeHash(messageBytes);
                return Base64UrlEncode(hash);
            }
        }

        private static string Base64UrlEncode(string input)
        {
            return Base64UrlEncode(Encoding.UTF8.GetBytes(input));
        }

        private static string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }
    }
}
