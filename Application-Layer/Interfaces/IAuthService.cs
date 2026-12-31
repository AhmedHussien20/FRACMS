using Application_Layer.DTOs;
using Domain_Layer.Models;
using System.Threading.Tasks;

namespace Application_Layer.Interfaces
{
    /// <summary>Access and refresh tokens of the portal login.</summary>
    public interface IAuthService
    {
        /// <summary>After a successful login: a new access token and a new refresh token (saved to the database).</summary>
        Task<AuthTokensDto> IssueTokensAsync(UsersModel user);

        /// <summary>A valid refresh token gives new tokens and replaces itself (the old one stops working). Null when it is not valid.</summary>
        Task<AuthTokensDto> RefreshAsync(string refreshToken);

        /// <summary>Ends this refresh token. An unknown token is ignored.</summary>
        Task LogoutAsync(string refreshToken);
    }
}
