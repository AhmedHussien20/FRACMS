using Application_Layer.Interfaces;
using Crop_Management_System.Services;
using Domain_Layer.Enums;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Crop_Management_System.Pages.Views.Authorisation
{
    [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
    public class passwordResetModel : PageModel
    {
        private readonly IDataService _db;
        private readonly IConfiguration _config;
        private CookieHandler _cookieHandler;
        private EmailHandler _emailHandler = new EmailHandler();
        private readonly ILogger<passwordResetModel> _logger;

        [BindProperty(SupportsGet = true)]
        public bool hasError { get; set; } = false;
        [BindProperty(SupportsGet = true)]
        public bool accountReset { get; set; } = false;
        [BindProperty(SupportsGet = true)]
        public string key { get; set; }
        [BindProperty(SupportsGet = true)]
        public string message { get; set; }
        [BindProperty(SupportsGet = true)]
        public string email { get; set; }

        public passwordResetModel(IDataService db, IConfiguration config, ILogger<passwordResetModel> logger)
        {
            _db = db;
            _config = config;
            _logger = logger;

        }

        // GET /Views/Authorisation/passwordReset
        public void OnGet()
        {
        }

        // POST /Views/Authorisation/passwordReset?handler=SendResetCode
        public async Task<IActionResult> OnPostSendResetCodeAsync([FromBody] SendResetCodeDto dto)
        {
            try
            {

                if (dto == null || string.IsNullOrWhiteSpace(dto.Email))
                {
                    return new JsonResult(new { message = "Email is required" }) { StatusCode = 400 };
                }
                _logger.LogInformation("UsersGetByEmail");
                var isExist = await _db.UsersGetByEmail(dto.Email);
                if (isExist == null)
                {
                    return new JsonResult(new { message = "Account does not exist" }) { StatusCode = 400 };
                }
                _logger.LogInformation("Before Send Email");

                await _emailHandler.passwordResetEmailAsync(
                    context: HttpContext,
                    _config: _config,
                    email: isExist.Email,
                    key: isExist.SecurityStamp);
                _logger.LogInformation("After Send Email");
                return new JsonResult(new { message = $"Account Reset Link Sent To {dto.Email}" });
            }
            catch (Exception e)
            {
                return new JsonResult(new { message = e.Message }) { StatusCode = 500 };
            }
        }

        // POST /Views/Authorisation/passwordReset?handler=UsersResetPassword
        // Handles BOTH: (a) reset via emailed key, and (b) change default/old password
        public async Task<IActionResult> OnPostUsersResetPasswordAsync([FromBody] ResetPasswordDto dto)
        {
            try
            {
                _cookieHandler = new CookieHandler(Response);

                if (dto == null)
                {
                    return new JsonResult(new { message = "Invalid request" }) { StatusCode = 400 };
                }

                // Case A: Reset via emailed key (forgot password flow)
                if (!string.IsNullOrWhiteSpace(dto.Key))
                {
                    var users = new ResetPasswordModel()
                    {
                        defaultPasswoord = dto.Key.Trim(),
                        newPassword = dto.NewPassword
                    };

                    await _db.UsersResetPassword(users, dto.Key);
                    return new JsonResult(new { message = "Password reset successfully" });
                }

                // Case B: Change default/old password (logged-in flow)
                if (dto.NewPassword == dto.DefaultPasswoord)
                {
                    return new JsonResult(new { message = "New password cannot be the same as old password" }) { StatusCode = 400 };
                }

                var userEmail = _cookieHandler.getCookie(CookieValues.userEmail, Request);
                if (string.IsNullOrWhiteSpace(userEmail))
                {
                    return new JsonResult(new { message = "Session expired. Please login again." }) { StatusCode = 400 };
                }

                var loginModel = new UsersModel()
                {
                    Email = userEmail,
                    Password = dto.DefaultPasswoord
                };

                var isValid = await _db.UsersPortalLogin(loginModel);
                if (isValid == null)
                {
                    return new JsonResult(new { message = "Incorrect default password entered." }) { StatusCode = 400 };
                }

                var model = new ResetPasswordModel()
                {
                    defaultPasswoord = dto.DefaultPasswoord,
                    newPassword = dto.NewPassword,
                    userId = isValid.Id
                };

                await _db.UsersResetPassword(model, null);

                _cookieHandler.Set(CookieValues.userId.ToString(), isValid.Id.ToString(), 10);
                _cookieHandler.Set(CookieValues.userName.ToString(), isValid.FirstName + ' ' + isValid.LastName, 10);
                _cookieHandler.Set(CookieValues.userEmail.ToString(), isValid.Email, 10);
                _cookieHandler.Set(CookieValues.userRole.ToString(), isValid.RolesModel.Title, 10);

                return new JsonResult(new { message = "Password reset successfully" });
            }
            catch (Exception e)
            {
                return new JsonResult(new { message = e.Message }) { StatusCode = 500 };
            }
        }
    }

    public class SendResetCodeDto
    {
        public string Email { get; set; }
    }

    public class ResetPasswordDto
    {
        public string Key { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmNewPassword { get; set; }
        public string DefaultPasswoord { get; set; }
    }
}