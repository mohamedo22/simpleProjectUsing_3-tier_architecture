using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using tranProject.Models.DTOs;
using tranProject.Models.JWTConfig;

namespace tranProject.BusinessLL.JWT
{
    public class Token : IToken
    {
        private readonly JWTConfigration JWTConfigration;

        public Token(IOptions<JWTConfigration> jWTConfigration)
        {
            JWTConfigration = jWTConfigration.Value;
        }

        public string GenerateToken(POSTUserDTO userDTO, char role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userDTO.UserName),
            };
            if (char.ToLower(role) == 'a')
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }
            else if (char.ToLower(role) == 'u')
            {
                claims.Add(new Claim(ClaimTypes.Role, "User"));
            }
            var encodedKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JWTConfigration.Key));
            var increptedKey = new SigningCredentials(encodedKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: JWTConfigration.Issuer,
                audience: JWTConfigration.Audience,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: increptedKey,
                claims: claims
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
