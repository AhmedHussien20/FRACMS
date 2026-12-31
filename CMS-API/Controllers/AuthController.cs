using Application_Layer.DTOs;
using Application_Layer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace CMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IAuthService _authService;

        public AuthController(IConfiguration configuration, IAuthService authService)
        {
            _configuration = configuration;
            _authService = authService;
        }

        /// <summary>
        /// Portal login tokens: a valid refresh token gives a new access token and a new refresh token.
        /// The refresh token sent here stops working. 401 when it is not valid (sign in again).
        /// </summary>
        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            var tokens = await _authService.RefreshAsync(request?.RefreshToken);
            if (tokens == null)
                return Unauthorized(new { error = true, errorMessage = "The session has ended. Sign in again." });

            return Ok(tokens);
        }

        /// <summary>Ends the portal session of this refresh token. An unknown token is ignored.</summary>
        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
        {
            await _authService.LogoutAsync(request?.RefreshToken);
            return Ok(new { error = false });
        }
        [AllowAnonymous]
        [ApiExplorerSettings(GroupName = "special")]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var configUser = _configuration["BankCallback:Username"];
            var configPass = _configuration["BankCallback:Password"];

            if (request.Username != configUser || request.Password != configPass)
                return Unauthorized("Invalid credentials");

            var claims = new[]
            {
            new Claim(ClaimTypes.Name, request.Username)
        };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(_configuration["Jwt:ExpireMinutes"])),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}
