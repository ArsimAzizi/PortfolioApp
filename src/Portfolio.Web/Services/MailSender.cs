using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using Portfolio.Core.Entities;

namespace Portfolio.Web.Services;

public interface IMailSender
{
    bool IsConfigured { get; }
    Task SendAsync(ContactMessage message, CancellationToken cancellation);
}

public class SmtpMailSender(IOptions<SmtpOptions> options) : IMailSender
{
    private readonly SmtpOptions _options = options.Value;

    public bool IsConfigured => _options.IsConfigured;

    public async Task SendAsync(ContactMessage message, CancellationToken cancellation)
    {
        using var client = new SmtpClient(_options.Host, _options.Port) { EnableSsl = _options.UseTls };
        if (!string.IsNullOrWhiteSpace(_options.User))
        {
            client.Credentials = new NetworkCredential(_options.User, _options.Password);
        }

        using var mail = new MailMessage(_options.From!, _options.To!)
        {
            Subject = $"Portfolio message from {message.Name}",
            Body = $"{message.Body}\n\n{message.Name}, {message.Email}"
        };
        mail.ReplyToList.Add(new MailAddress(message.Email, message.Name));
        await client.SendMailAsync(mail, cancellation);
    }
}
