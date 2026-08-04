using MailKit.Net.Smtp;
using MimeKit;
using NotificationService.API.Domain.Interfaces;

namespace NotificationService.API.Infrastructure.Service
{
    public class MailKitService : IMailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<MailKitService> _logger;

        public MailKitService(IConfiguration config, ILogger<MailKitService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_config["Mail:FromName"] ?? "Casino Atlantic City", _config["Mail:User"]!));
                message.To.Add(MailboxAddress.Parse(toEmail));
                message.Subject = subject;
                message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(_config["Mail:Host"] ?? "smtp.gmail.com", int.Parse(_config["Mail:Port"] ?? "587"),
                    MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_config["Mail:User"]!, _config["Mail:Password"]!);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
                _logger.LogInformation("Correo electrónico enviado a {To}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "No se pudo enviar el correo electrónico a {To}", toEmail);
                throw;
            }
        }
    }
}
