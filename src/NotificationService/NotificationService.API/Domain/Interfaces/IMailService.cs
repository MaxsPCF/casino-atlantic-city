namespace NotificationService.API.Domain.Interfaces
{
    public interface IMailService
    {
        Task SendAsync(string toEmail, string subject, string htmlBody);
    }
}
