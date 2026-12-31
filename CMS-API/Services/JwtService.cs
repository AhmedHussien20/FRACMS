using Application_Layer.Interfaces;
using Domain_Layer.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CMS_API.Services
{
    public class JwtService : IJwtService
    {
        private const int DefaultAccessTokenMinutes = 480;
        private const int DefaultRefreshTokenDays = 7;

        private readonly IConfiguration _config;

        public JwtService(IConfiguration config)
        {
            _config = config;
        }

        public string CreateAccessToken(UsersModel user, out DateTime expiresAtUtc)
        {
            var jwtKey = _config["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(jwtKey))
                throw new InvalidOperationException("JWT signing key (Jwt:Key) is not configured.");

            var minutes = int.TryParse(_config["Jwt:AccessTokenMinutes"], out var m) && m > 0 ? m : DefaultAccessTokenMinutes;
            expiresAtUtc = DateTime.UtcNow.AddMinutes(minutes);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expiresAtUtc,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string CreateRefreshToken(out DateTime expiresAtUtc)
        {
            var days = int.TryParse(_config["Jwt:RefreshTokenDays"], out var d) && d > 0 ? d : DefaultRefreshTokenDays;
            expiresAtUtc = DateTime.UtcNow.AddDays(days);

            var bytes = new byte[48];
            RandomNumberGenerator.Fill(bytes);
            return Base64UrlEncoder.Encode(bytes);
        }

        public string HashRefreshToken(string refreshToken)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(refreshToken ?? string.Empty));
            return Convert.ToHexString(bytes);
        }
    }
}
