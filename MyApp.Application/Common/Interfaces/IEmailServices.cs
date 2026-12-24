namespace MyApp.Application.Common.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string templateName, object model, CancellationToken cancellationToken = default);
        Task SendPasswordResetAsync(string toEmail, string fullName, string token);
    }
}