using Domain_Layer.Models;
using System;

namespace Application_Layer.Interfaces
{
    /// <summary>Makes the JWT access tokens and the refresh tokens of the portal login.</summary>
    public interface IJwtService
    {
        /// <summary>A signed access token for this user, valid for Jwt:AccessTokenMinutes.</summary>
        string CreateAccessToken(UsersModel user, out DateTime expiresAtUtc);

        /// <summary>A new random refresh token, valid for Jwt:RefreshTokenDays.</summary>
        string CreateRefreshToken(out DateTime expiresAtUtc);

        /// <summary>The SHA-256 of a refresh token: only this is stored in the database.</summary>
        string HashRefreshToken(string refreshToken);
    }
}
