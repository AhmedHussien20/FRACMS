using System;

namespace Application_Layer.DTOs
{
    /// <summary>The tokens a portal login or a refresh hands out.</summary>
    public class AuthTokensDto
    {
        /// <summary>The JWT access token: send it as "Authorization: Bearer {token}".</summary>
        public string Token { get; set; }
        public DateTime TokenExpiry { get; set; }

        /// <summary>Exchanged at api/auth/refresh for a new access token and a new refresh token.</summary>
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiry { get; set; }
    }

    /// <summary>A refresh token from login or from the last refresh.</summary>
    public class RefreshTokenRequest
    {
        public string RefreshToken { get; set; }
    }
}
