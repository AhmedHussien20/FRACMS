using Application_Layer.DTOs;
using Application_Layer.Interfaces;
using Domain_Layer.Models;
using System.Threading.Tasks;

namespace CMS_API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IDataService _db;
        private readonly IJwtService _jwt;

        public AuthService(IDataService db, IJwtService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        public async Task<AuthTokensDto> IssueTokensAsync(UsersModel user)
        {
            var refreshToken = _jwt.CreateRefreshToken(out var refreshExpiry);
            await _db.RefreshTokensCreate(user.Id, _jwt.HashRefreshToken(refreshToken), refreshExpiry);

            return Build(user, refreshToken, refreshExpiry);
        }

        public async Task<AuthTokensDto> RefreshAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return null;

            var newRefreshToken = _jwt.CreateRefreshToken(out var refreshExpiry);
            var user = await _db.RefreshTokensRotate(
                _jwt.HashRefreshToken(refreshToken),
                _jwt.HashRefreshToken(newRefreshToken),
                refreshExpiry);

            return user == null ? null : Build(user, newRefreshToken, refreshExpiry);
        }

        public async Task LogoutAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return;

            await _db.RefreshTokensRevoke(_jwt.HashRefreshToken(refreshToken));
        }

        private AuthTokensDto Build(UsersModel user, string refreshToken, System.DateTime refreshExpiry)
        {
            var accessToken = _jwt.CreateAccessToken(user, out var accessExpiry);
            return new AuthTokensDto
            {
                Token = accessToken,
                TokenExpiry = accessExpiry,
                RefreshToken = refreshToken,
                RefreshTokenExpiry = refreshExpiry
            };
        }
    }
}
