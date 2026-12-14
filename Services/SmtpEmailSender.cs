using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using RoomRadar.Data;
using RoomRadar.Models;

namespace RoomRadar.Services;

/// <summary>
/// Sends the verification message through SMTP and keeps a delivery note in SQL Server.
/// The note does not store the code. The code is already hashed on the login record.
/// </summary>
public class SmtpEmailSender : IEmailSender
{
    private readonly AppDbContext _db;
    private readonly MailSettings _mail;

    public SmtpEmailSender(AppDbContext db, IOptions<MailSettings> mail)
    {
        _db = db;
        _mail = mail.Value;
    }

    public async Task SendAsync(string toAddress, string subject, string body, CancellationToken cancellationToken = default)
    {
        if (!_mail.IsConfigured)
            throw new InvalidOperationException("Mail is not configured. Set Mail:Host, Mail:FromAddress, Mail:Username, and Mail:Password.");

        var to = toAddress.Trim();
        using var message = new MailMessage
        {
            From = new MailAddress(_mail.FromAddress.Trim(), _mail.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };
        message.To.Add(new MailAddress(to));

#pragma warning disable SYSLIB0014
        using var client = new SmtpClient(_mail.Host.Trim(), _mail.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_mail.Username.Trim(), _mail.Password)
        };

        await client.SendMailAsync(message, cancellationToken);
#pragma warning restore SYSLIB0014

        _db.EmailMessages.Add(new EmailMessage
        {
            ToAddress = to.ToLowerInvariant(),
            Subject = subject,
            Body = "Verification code sent.",
            CreatedAtUtc = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(cancellationToken);
    }
}
