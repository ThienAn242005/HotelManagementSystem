namespace Application.Interfaces.IServices
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);

        Task SendPasswordResetEmailAsync(string to, string token);

        Task SendWelcomeEmailAsync(string to, string username);
    }
}