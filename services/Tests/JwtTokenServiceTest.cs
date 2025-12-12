using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using UserService.Infrastructure.Security;
using FluentAssertions;
namespace Tests
{
    public class JwtTokenServiceTest
    {
        private readonly JwtTokenService _jwtTokenService;
        private readonly IConfiguration _configuration;
        public JwtTokenServiceTest()
        {
            var inMemorySettings = new Dictionary<string, string> {
                {"JwtSettings:SecretKey", "ThisIsA256BitLongSecretKeyForJWTAuth123456!"},
                {"JwtSettings:Issuer", "YourIssuer"},
                {"JwtSettings:Audience", "YourAudience"},
                {"JwtSettings:ExpiryMinutes", "60"}
             };
            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();
            _jwtTokenService = new JwtTokenService(_configuration);
        }

        [Fact]
        public void GenerateToken_ValidEmail_ReturnsAuthResponseDto()
        {
            // Arrange
            var email = "test@example.com";
            // Act
            var result = _jwtTokenService.GenerateToken(email);
            // Assert
            Assert.NotNull(result);
            Assert.Equal(email, result.Email);
            Assert.False(string.IsNullOrEmpty(result.Token));

            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var token = tokenHandler.ReadJwtToken(result.Token);

            token.Audiences.Should().Contain(_configuration["JwtSettings:Audience"]);
        }
    }
}
