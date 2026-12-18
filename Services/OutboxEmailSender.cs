using RoomRadar.Data;
using RoomRadar.Models;

namespace RoomRadar.Services;

/// <summary>
/// Local email provider. Messages are stored in SQL Server so sign-up can be tested without a PUP mailbox.
/// </summary>
public class OutboxEmailSender : IEmailSender
{
    private readonly AppDbContext _db;

    public OutboxEmailSender(AppDbContext db)
    {
        _db = db;
    }

    public async Task SendAsync(string toAddress, string subject, string body, CancellationToken cancellationToken = default, bool isHtml = false)
    {
        var stored = subject.Contains("invitation", StringComparison.OrdinalIgnoreCase)
            ? "Invitation sent."
            : body;
        _db.EmailMessages.Add(new EmailMessage
        {
            ToAddress = toAddress.Trim().ToLowerInvariant(),
            Subject = subject,
            Body = stored,
            CreatedAtUtc = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(cancellationToken);
    }
}
