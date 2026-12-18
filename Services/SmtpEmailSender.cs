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

    public async Task SendAsync(string toAddress, string subject, string body, CancellationToken cancellationToken = default, bool isHtml = false)
    {
        if (!_mail.IsConfigured)
            throw new InvalidOperationException("Mail is not configured. Set Mail:Host, Mail:FromAddress, Mail:Username, and Mail:Password.");

        var to = toAddress.Trim();
        using var message = new MailMessage
        {
            From = new MailAddress(_mail.FromAddress.Trim(), _mail.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = isHtml
        };
        message.To.Add(new MailAddress(to));

#pragma warning disable SYSLIB0014
        using var client = new SmtpClient(_mail.Host.Trim(), _mail.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_mail.Username.Trim(), _mail.Password)
        };

        try
        {
            await client.SendMailAsync(message, cancellationToken);
        }
        catch (SmtpException ex)
        {
            var rejected = ex.Message.Contains("5.7.8", StringComparison.Ordinal)
                || ex.Message.Contains("Username and Password not accepted", StringComparison.OrdinalIgnoreCase)
                || ex.StatusCode == SmtpStatusCode.ClientNotPermitted;
            throw new InvalidOperationException(
                rejected
                    ? "Gmail refused the RoomRadar mailbox sign-in. Create an app password for the sending account, then restart the app."
                    : "The email could not be sent. Check the address and try again.",
                ex);
        }
#pragma warning restore SYSLIB0014

        _db.EmailMessages.Add(new EmailMessage
        {
            ToAddress = to.ToLowerInvariant(),
            Subject = subject,
            Body = subject.Contains("invitation", StringComparison.OrdinalIgnoreCase)
                ? "Invitation sent."
                : "Verification code sent.",
            CreatedAtUtc = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(cancellationToken);
    }
}
