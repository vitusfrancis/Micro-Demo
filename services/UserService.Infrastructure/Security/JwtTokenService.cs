using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;   
using Microsoft.IdentityModel.Tokens;
using UserService.Application.DTOs;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace UserService.Infrastructure.Security
{
    public class JwtTokenService
    {
        private readonly IConfiguration _config;
        public JwtTokenService(IConfiguration configuration)
        {
                _config = configuration;    
        }
        public AuthResponseDto GenerateToken(string email)
        {

            var jwtSettings=_config.GetSection("JwtSettings");
            var secretKey = jwtSettings.GetValue<string>("SecretKey");
            var issuer = jwtSettings.GetValue<string>("Issuer");
            var audience = jwtSettings.GetValue<string>("Audience");
            var expiryMinutes = jwtSettings.GetValue<int>("ExpiryMinutes");

            var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);    

            var claims=new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,email),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
            };

            var token=new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new AuthResponseDto
            {
                Token=new JwtSecurityTokenHandler().WriteToken(token),
                Email=email,
                Expiration =DateTime.UtcNow.AddMinutes(expiryMinutes)
            };
                
        }
    }
}
