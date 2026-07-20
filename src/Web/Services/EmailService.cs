using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Web.Services;

public class SmtpSettings
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string From { get; set; } = "";
    public string To { get; set; } = "";
}

public class EmailService(IConfiguration config, ILogger<EmailService> logger)
{
    readonly SmtpSettings _smtp = config.GetSection("Smtp").Get<SmtpSettings>() ?? new();

    public async Task SendContactAsync(string firstName, string lastName, string email,
        string organization, string service, string message)
    {
        var body = $"""
            New contact form submission from the Login Public website.

            Name:         {firstName} {lastName}
            Email:        {email}
            Organization: {(string.IsNullOrWhiteSpace(organization) ? "—" : organization)}
            Service:      {(string.IsNullOrWhiteSpace(service) ? "—" : service)}

            Message:
            {message}
            """;

        await SendAsync(
            to: _smtp.To,
            subject: $"[Login Public] Contact: {firstName} {lastName}",
            body: body,
            replyTo: email);
    }

    async Task SendAsync(string to, string subject, string body, string? replyTo = null)
    {
        if (string.IsNullOrWhiteSpace(_smtp.Host))
        {
            logger.LogWarning("SMTP not configured — email not sent. Subject: {Subject}", subject);
            return;
        }

        try
        {
            var mime = new MimeMessage();
            mime.From.Add(new MailboxAddress("Login Public", _smtp.From));
            mime.To.Add(MailboxAddress.Parse(to));
            if (replyTo is not null) mime.ReplyTo.Add(MailboxAddress.Parse(replyTo));
            mime.Subject = subject;
            mime.Body = new TextPart("plain") { Text = body };

            using var client = new SmtpClient();
            await client.ConnectAsync(_smtp.Host, _smtp.Port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_smtp.Username, _smtp.Password);
            await client.SendAsync(mime);
            await client.DisconnectAsync(true);

            logger.LogInformation("Email sent to {To} — {Subject}", to, subject);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email: {Subject}", subject);
            throw;
        }
    }
}
