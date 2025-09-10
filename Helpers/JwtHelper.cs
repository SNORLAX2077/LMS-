using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LMSBackend.Models;
using Microsoft.IdentityModel.Tokens;

namespace LMSBackend.Helpers
{
    public class JwtHelper
    {
        public static string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("uT8ZxLp49mV7aQoCbYk1DnGEhrBsM3Wf"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "LMSApp",
                audience: "LMSUsers",
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

