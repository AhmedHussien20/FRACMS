using System;

namespace CMS_API.Models
{
    /// <summary>The portal login response: the usual user data plus the JWT tokens.</summary>
    public class LoginResponseModel : ResponseModel
    {
        /// <summary>The JWT access token: send it as "Authorization: Bearer {token}".</summary>
        public string token { get; set; }
        public DateTime? tokenExpiry { get; set; }

        /// <summary>Exchanged at api/auth/refresh for a new access token and a new refresh token.</summary>
        public string refreshToken { get; set; }
        public DateTime? refreshTokenExpiry { get; set; }
    }
}
