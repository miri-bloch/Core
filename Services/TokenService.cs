using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Book.Services
{
    public class TokenService
    {
        // לא מחזיקים מחליף מטמון: ה-JWT נוצר ישירות ולא נשמר בשרת
        private static readonly SymmetricSecurityKey Key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("B7nLp3ZqVr6Ty0WxCs2DfGh8JkLm4NpQrSt9UvXy"));
        private static readonly string Issuer = "https://book-demo.com";

        public static SecurityToken GetToken(List<Claim> claims) =>
            new JwtSecurityToken(
                Issuer,
                Issuer,
                claims,
                expires: DateTime.Now.AddDays(30.0),
                signingCredentials: new SigningCredentials(Key, SecurityAlgorithms.HmacSha256)
            );

        public static TokenValidationParameters GetTokenValidationParameters() =>
            new TokenValidationParameters
            {
                ValidIssuer = Issuer,
                ValidAudience = Issuer,
                IssuerSigningKey = Key,
                ClockSkew = TimeSpan.Zero // ביטול ההשהיה של 5 דקות אחרי פקיעת התוקף
            };

        public static string WriteToken(SecurityToken token) =>
            new JwtSecurityTokenHandler().WriteToken(token);
    }
}
