using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace SocietyManager.Services;

public interface IEmailSender
{
    bool IsConfigured { get; }
    Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken);
}

public sealed class SmtpEmailSender(IConfiguration configuration) : IEmailSender
{
    private string? Host => configuration["Email:SmtpHost"];
    private int Port => int.TryParse(configuration["Email:SmtpPort"], out var port) ? port : 587;
    private bool EnableSsl => bool.TryParse(configuration["Email:EnableSsl"], out var enabled) && enabled;
    private string? UserName => configuration["Email:UserName"];
    private string? Password => configuration["Email:Password"];
    private string? FromAddress => configuration["Email:FromAddress"];
    private string FromName => configuration["Email:FromName"] ?? "Society Manager";

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Host)
        && Port is > 0 and <= 65535
        && !string.IsNullOrWhiteSpace(FromAddress)
        && (string.IsNullOrWhiteSpace(UserName) == string.IsNullOrWhiteSpace(Password));

    public async Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken)
    {
        if (!IsConfigured)
            throw new InvalidOperationException("SMTP email settings are incomplete.");

        using var message = new MailMessage
        {
            From = new MailAddress(FromAddress!, FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };
        message.To.Add(new MailAddress(recipient));

        using var client = new SmtpClient(Host!, Port)
        {
            EnableSsl = EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Timeout = 15000
        };
        if (!string.IsNullOrWhiteSpace(UserName))
            client.Credentials = new NetworkCredential(UserName, Password ?? "");

        await client.SendMailAsync(message, cancellationToken);
    }
}
