using Application.Interfaces.IServices;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var smtpHost = _configuration["Smtp:Host"];
            var smtpPort = int.Parse(_configuration["Smtp:Port"]);
            var fromEmail = _configuration["Smtp:Email"];
            var password = _configuration["Smtp:Password"];

            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(fromEmail, password),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(fromEmail, "Royal Resort"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(to);

            await client.SendMailAsync(mail);
        }

        public async Task SendPasswordResetEmailAsync(string to, string token)
        {
            string subject = "Yêu Cầu Khôi Phục Mật Khẩu - Royal Resort";
            string body = $@"
                <div style='font-family: Arial, sans-serif; border: 1px solid #ddd; padding: 20px; max-width: 600px;'>
                    <h2 style='color: #b8860b;'>Khôi Phục Mật Khẩu</h2>
                    <p>Chúng tôi đã nhận được yêu cầu khôi phục mật khẩu cho tài khoản của bạn.</p>
                    <div style='background: #f4f4f4; padding: 15px; font-size: 24px; font-weight: bold; text-align: center; letter-spacing: 5px;'>
                        {token}
                    </div>
                    <p>Mã xác nhận có hiệu lực trong 15 phút.</p>
                    <hr />
                    <p style='font-size: 12px; color: #888;'>Royal Resort</p>
                </div>";

            await SendEmailAsync(to, subject, body);
        }

        public async Task SendWelcomeEmailAsync(string to, string username)
        {
            string subject = "Chào Mừng Bạn Đến Với Royal Resort";
            string body = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px; max-width: 600px;'>
                    <h2 style='color: #b8860b;'>Chào mừng, {username}</h2>
                    <p>Tài khoản của bạn đã được tạo thành công.</p>
                    <p>Chúc bạn có trải nghiệm tuyệt vời tại Royal Resort.</p>
                </div>";

            await SendEmailAsync(to, subject, body);
        }
    }
}
