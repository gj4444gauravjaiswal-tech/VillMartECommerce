using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using System.Reflection;
using System.Text.Encodings.Web;

namespace MyApp.Infrastructure.ExternalServices.Email
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly FrontendSettings _frontendSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IOptions<EmailSettings> settings,
            IOptions<FrontendSettings> frontendSettings,
            ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _frontendSettings = frontendSettings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string templateName, object model, CancellationToken cancellationToken = default)
        {
            try
            {
                var template = await LoadTemplateAsync(templateName, cancellationToken);
                var htmlBody = ReplacePlaceholders(template, model);

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(
                    string.IsNullOrWhiteSpace(_settings.SenderName) ? "VillageMart" : _settings.SenderName,
                    _settings.SenderEmail));
                message.To.Add(MailboxAddress.Parse(toEmail));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = htmlBody };

                using var client = new SmtpClient();
                await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls, cancellationToken);
                await client.AuthenticateAsync(_settings.UserName, _settings.Password, cancellationToken);
                await client.SendAsync(new MailKit.SendRequest(message), cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);

                _logger.LogInformation("Email sent to {Email} using template {Template}", toEmail, templateName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email} using template {Template}", toEmail, templateName);
                throw;
            }
        }

        public async Task SendPasswordResetAsync(string toEmail, string fullName, string token)
        {
            string baseUrl = (_frontendSettings.BaseUrl ?? "http://localhost:5173").TrimEnd('/');
            string resetUrl = $"{baseUrl}/reset-password?token={Uri.EscapeDataString(token)}";

            await SendEmailAsync(
                toEmail,
                "Reset Your VillageMart Password",
                "Auth/ForgotPasswordEmail.html",
                new
                {
                    Name = fullName,
                    ResetUrl = resetUrl
                });
        }

        private static async Task<string> LoadTemplateAsync(string templateName, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(templateName) || templateName.Contains("..") || !templateName.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Invalid Email Template Name");
            }

            var resourceName = $"{typeof(EmailService).Namespace}.Templates." + templateName.Replace('\\', '.').Replace('/', '.');
            var assembly = typeof(EmailService).Assembly;

            await using var stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new FileNotFoundException($"Email template not found: {resourceName}");

            using var reader = new StreamReader(stream);
            return await reader.ReadToEndAsync(cancellationToken);
        }

        private static string ReplacePlaceholders(string template, object model)
        {
            if (model == null)
                return template;

            foreach (PropertyInfo property in model.GetType().GetProperties())
            {
                var value = property.GetValue(model)?.ToString() ?? string.Empty;

                template = template.Replace(
                    $"{{{{{property.Name}}}}}",
                    HtmlEncoder.Default.Encode(value),
                    StringComparison.OrdinalIgnoreCase);
            }

            return template;
        }
    }
}
