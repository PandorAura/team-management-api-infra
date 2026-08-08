using MailKit.Net.Smtp;
using MimeKit;

namespace TeamManagerAPI.services;

public class EmailService
{
    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var email = new MimeMessage();

        email.From.Add(MailboxAddress.Parse("noreply@teamflow.local"));
        email.To.Add(MailboxAddress.Parse(to));

        email.Subject = subject;

        email.Body = new TextPart("html")
        {
            Text = body
        };

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync("mailhog", 1025, false);

        await smtp.SendAsync(email);

        await smtp.DisconnectAsync(true);
    }
}