using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace sales_buy
{
    public static class JwtGenerator
    {
        //    public static string GenerateJWT(string clientId, string secretKey)
        //    {
        //        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        //        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        //        var now = DateTime.UtcNow;

        //        var tokenDescriptor = new SecurityTokenDescriptor
        //        {
        //            Issuer = clientId,
        //            Audience = "https://backend.jofotara.gov.jo", // ✅ العنوان الصحيح
        //            NotBefore = now,
        //            Expires = now.AddMinutes(5), // ⏱ مدة صلاحية قصيرة
        //            SigningCredentials = credentials
        //            // ✅ لا حاجة لـ Subject أو Claims
        //        };

        //        var tokenHandler = new JwtSecurityTokenHandler();
        //        var token = tokenHandler.CreateToken(tokenDescriptor);

        //        return tokenHandler.WriteToken(token);
        //    }
        public static string GenerateJWT(string clientId, string secretKey)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = clientId,
                Audience = "https://backend.jofotara.gov.jo", // ✅ مهم جدًا
                Expires = DateTime.UtcNow.AddMinutes(5),
                SigningCredentials = credentials,
                Subject = new ClaimsIdentity(new[]
                {
                new Claim("client_id", clientId)
            })
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);
        }

    }
}
   

