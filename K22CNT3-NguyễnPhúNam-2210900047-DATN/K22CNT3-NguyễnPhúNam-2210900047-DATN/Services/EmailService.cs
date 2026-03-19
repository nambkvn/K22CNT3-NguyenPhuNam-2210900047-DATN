using System.Net;
using System.Net.Mail;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpUsername = _configuration["EmailSettings:SmtpUsername"];
            var smtpPassword = _configuration["EmailSettings:SmtpPassword"];

            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(smtpUsername, smtpPassword)
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(smtpUsername, "PhuNam Marketplace"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string userName)
        {
            var subject = "Chào mừng đến với PhuNam Marketplace!";
            var body = $@"
                <h2>Xin chào {userName}!</h2>
                <p>Cảm ơn bạn đã đăng ký tài khoản tại PhuNam Marketplace.</p>
                <p>Bạn có thể bắt đầu mua bán ngay bây giờ!</p>
                <p>Trân trọng,<br/>PhuNam Team</p>
            ";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendProductApprovedEmailAsync(string toEmail, string productTitle)
        {
            var subject = "Sản phẩm đã được duyệt!";
            var body = $@"
                <h2>Sản phẩm của bạn đã được duyệt!</h2>
                <p>Sản phẩm <strong>{productTitle}</strong> đã được admin phê duyệt và hiển thị trên hệ thống.</p>
                <p>Trân trọng,<br/>PhuNam Team</p>
            ";

            await SendEmailAsync(toEmail, subject, body);
        }
    }
}
