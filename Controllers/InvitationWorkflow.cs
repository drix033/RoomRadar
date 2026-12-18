using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;
using Room_Radar_App.Models.ViewModels;
using RoomRadar.Services;

namespace Room_Radar_App.Controllers;

internal static class InvitationWorkflow
{
    public static async Task<(bool Ok, string Message)> DeliverAsync(
        IEmailSender mailer,
        InvitationIssue issued,
        string? acceptUrl,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(acceptUrl))
        {
            InvitationRegistry.Discard(issued.Id);
            return (false, "The invitation link could not be created.");
        }

        var invite = issued.Invite;
        var mail = InvitationMail.Compose(
            invite.Role,
            invite.InvitedByName,
            acceptUrl,
            invite.ExpiresAt,
            invite.Section,
            invite.Subject);
        try
        {
            await mailer.SendAsync(invite.Email, mail.Subject, mail.Body, cancellationToken, isHtml: true);
        }
        catch (InvalidOperationException ex)
        {
            InvitationRegistry.Discard(issued.Id);
            return (false, ex.Message);
        }

        return (true, $"Invitation sent to {invite.Email}.");
    }

    public static async Task<(bool Ok, string Message)> ResendAsync(
        IEmailSender mailer,
        IUrlHelper url,
        HttpRequest request,
        string id,
        string actorEmail,
        CancellationToken cancellationToken)
    {
        if (!InvitationRegistry.TryStageResend(id, actorEmail, out var rawToken, out var invite) || invite is null)
            return (false, "That invitation cannot be resent.");

        var acceptUrl = url.Action("Invite", "Auth", new { token = rawToken }, request.Scheme);
        if (string.IsNullOrWhiteSpace(acceptUrl))
            return (false, "The invitation link could not be created.");

        var mail = InvitationMail.Compose(
            invite.Role,
            invite.InvitedByName,
            acceptUrl,
            DateTimeOffset.UtcNow.Add(InvitationRegistry.Lifetime),
            invite.Section,
            invite.Subject);
        try
        {
            await mailer.SendAsync(invite.Email, mail.Subject, mail.Body, cancellationToken, isHtml: true);
        }
        catch (InvalidOperationException ex)
        {
            return (false, ex.Message);
        }

        InvitationRegistry.CommitResend(id, rawToken);
        return (true, $"Invitation resent to {invite.Email}.");
    }

    public static IReadOnlyList<InvitationRow> RowsFor(string actorEmail)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila");
        return InvitationRegistry.SentBy(actorEmail).Select(invite =>
        {
            var status = InvitationRegistry.StatusOf(invite);
            var label = invite.Role switch
            {
                "utility" => "Utility",
                "beadle" => $"Beadle · {invite.Section} · {CourseCatalog.CodeFor(invite.Subject)} · {invite.Subject}",
                _ => "Professor"
            };
            return new InvitationRow
            {
                Id = invite.Id,
                Email = invite.Email,
                Section = invite.Section ?? string.Empty,
                Subject = invite.Subject ?? string.Empty,
                RoleLabel = label,
                Status = status,
                ExpiresLabel = TimeZoneInfo.ConvertTime(invite.ExpiresAt, zone).ToString("MMM d, yyyy h:mm tt"),
                CanRevoke = status == "pending",
                CanResend = status is "pending" or "expired"
            };
        }).ToList();
    }

    public static (bool Ok, string Message) Revoke(string id, string actorEmail)
    {
        var invite = InvitationRegistry.FindById(id);
        if (invite is null || !InvitationRegistry.Revoke(id, actorEmail))
            return (false, "That invitation cannot be revoked.");
        if (invite.Role == "beadle")
            PlaceholderFloorData.RemovePendingBeadle(invite.Email, invite.Section, invite.Subject);
        return (true, $"Revoked the invitation for {invite.Email}.");
    }
}
