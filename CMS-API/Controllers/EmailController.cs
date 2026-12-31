using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("[controller]")]
    public class EmailController : BaseController
    {
        private readonly IConfiguration _config;

        public EmailController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost]
        [Route("sendEmail")]
        public async Task<ActionResult<bool>> sendEmail([FromBody] EmailRequestDto model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.To) || string.IsNullOrWhiteSpace(model.Body))
                {
                    return BadRequest(new { error = true, errorMessage = "To and Body are required" });
                }

                string smtpHost = _config["SmtpSettings:Host"];
                int smtpPort = int.Parse(_config["SmtpSettings:Port"]);
                string smtpUsername = _config["SmtpSettings:Username"];
                string smtpPassword = _config["SmtpSettings:Password"];

                using (var message = new MailMessage())
                {
                    message.From = new MailAddress(smtpUsername, "FRA Crop Management System");
                    message.To.Add(new MailAddress(model.To));
                    message.Subject = model.Subject;
                    message.Body = model.Body;
                    message.IsBodyHtml = true;

                    using (var client = new SmtpClient(smtpHost, smtpPort))
                    {
                        client.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
                        client.EnableSsl = true;

                        await client.SendMailAsync(message);
                    }
                }

                return Ok(new { error = false, results = true });
            }
            catch (Exception e)
            {
                Debug.WriteLine($"sendEmail error: {e.Message}");
                return Ok(new { error = true, errorMessage = e.Message });
            }
        }
    }

    public class EmailRequestDto
    {
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
