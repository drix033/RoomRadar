using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace Room_Radar_App.Controllers;

internal static class InvitationRegistry
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);
    private static readonly ConcurrentDictionary<string, Invitation> Invitations = new(StringComparer.Ordinal);

    public static bool CanInvite(string actorRole, string targetRole) =>
        (actorRole, targetRole) switch
        {
            ("systemadmin", "utility") => true,
            ("utility", "professor") => true,
            ("professor", "beadle") => true,
            _ => false
        };

    public static InvitationIssue? Create(
        string email,
        string role,
        string invitedByEmail,
        string invitedByName,
        string? section = null,
        string? subject = null)
    {
        email = email.Trim().ToLowerInvariant();
        role = role.Trim().ToLowerInvariant();
        invitedByEmail = invitedByEmail.Trim().ToLowerInvariant();
        if (role is not ("utility" or "professor" or "beadle")) return null;
        if (HasOpenInvite(email, role, section, subject)) return null;

        var rawToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var invite = new Invitation
        {
            Id = Guid.NewGuid().ToString("N"),
            Email = email,
            Role = role,
            TokenHash = Hash(rawToken),
            InvitedByEmail = invitedByEmail,
            InvitedByName = invitedByName.Trim(),
            Section = section,
            Subject = subject,
            CreatedAt = DateTimeOffset.UtcNow,
            ExpiresAt = DateTimeOffset.UtcNow.Add(Lifetime)
        };
        Invitations[invite.Id] = invite;
        return new InvitationIssue(invite.Id, rawToken, invite);
    }

    public static bool TryGet(string? rawToken, out Invitation? invite)
    {
        invite = FindPending(rawToken);
        return invite is not null;
    }

    public static bool Consume(string? rawToken, out Invitation? invite)
    {
        invite = FindPending(rawToken);
        if (invite is null) return false;
        invite.AcceptedAt = DateTimeOffset.UtcNow;
        invite.TokenHash = string.Empty;
        return true;
    }

    public static Invitation? FindById(string? id) =>
        !string.IsNullOrWhiteSpace(id) && Invitations.TryGetValue(id, out var invite) ? invite : null;

    public static IReadOnlyList<Invitation> SentBy(string email)
    {
        email = email.Trim().ToLowerInvariant();
        return Invitations.Values
            .Where(invite => string.Equals(invite.InvitedByEmail, email, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(invite => invite.CreatedAt)
            .ToList();
    }

    public static bool Revoke(string id, string actorEmail)
    {
        if (!Invitations.TryGetValue(id, out var invite)) return false;
        if (!string.Equals(invite.InvitedByEmail, actorEmail.Trim(), StringComparison.OrdinalIgnoreCase)) return false;
        if (StatusOf(invite) != "pending") return false;
        invite.RevokedAt = DateTimeOffset.UtcNow;
        invite.TokenHash = string.Empty;
        return true;
    }

    public static bool TryStageResend(string id, string actorEmail, out string rawToken, out Invitation? invite)
    {
        rawToken = string.Empty;
        invite = null;
        if (!Invitations.TryGetValue(id, out var found)) return false;
        if (!string.Equals(found.InvitedByEmail, actorEmail.Trim(), StringComparison.OrdinalIgnoreCase)) return false;
        var status = StatusOf(found);
        if (status is not ("pending" or "expired")) return false;
        rawToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        invite = found;
        return true;
    }

    public static void CommitResend(string id, string rawToken)
    {
        if (!Invitations.TryGetValue(id, out var invite)) return;
        invite.TokenHash = Hash(rawToken);
        invite.RevokedAt = null;
        invite.CreatedAt = DateTimeOffset.UtcNow;
        invite.ExpiresAt = DateTimeOffset.UtcNow.Add(Lifetime);
    }

    public static void Discard(string id)
    {
        Invitations.TryRemove(id, out _);
    }

    public static string StatusOf(Invitation invite)
    {
        if (invite.AcceptedAt is not null) return "accepted";
        if (invite.RevokedAt is not null) return "revoked";
        if (invite.ExpiresAt <= DateTimeOffset.UtcNow) return "expired";
        return "pending";
    }

    public static List<StoredInvite> Export() =>
        Invitations.Values.Select(invite => new StoredInvite
        {
            Id = invite.Id,
            TokenHash = invite.TokenHash,
            Email = invite.Email,
            Role = invite.Role,
            InvitedByEmail = invite.InvitedByEmail,
            InvitedByName = invite.InvitedByName,
            Section = invite.Section,
            Subject = invite.Subject,
            CreatedAt = invite.CreatedAt,
            ExpiresAt = invite.ExpiresAt,
            AcceptedAt = invite.AcceptedAt,
            RevokedAt = invite.RevokedAt
        }).ToList();

    public static void Import(IEnumerable<StoredInvite>? invites)
    {
        Invitations.Clear();
        if (invites is null) return;
        foreach (var invite in invites)
        {
            var hash = string.IsNullOrWhiteSpace(invite.TokenHash)
                ? (string.IsNullOrWhiteSpace(invite.Token) ? string.Empty : Hash(invite.Token))
                : invite.TokenHash;
            var id = string.IsNullOrWhiteSpace(invite.Id) ? Guid.NewGuid().ToString("N") : invite.Id;
            if (invite.AcceptedAt is null && invite.RevokedAt is null && invite.ExpiresAt <= DateTimeOffset.UtcNow && string.IsNullOrWhiteSpace(hash))
                continue;
            Invitations[id] = new Invitation
            {
                Id = id,
                Email = invite.Email,
                Role = invite.Role,
                TokenHash = hash,
                InvitedByEmail = invite.InvitedByEmail,
                InvitedByName = invite.InvitedByName,
                Section = invite.Section,
                Subject = invite.Subject,
                CreatedAt = invite.CreatedAt == default ? invite.ExpiresAt.AddDays(-7) : invite.CreatedAt,
                ExpiresAt = invite.ExpiresAt,
                AcceptedAt = invite.AcceptedAt,
                RevokedAt = invite.RevokedAt
            };
        }
    }

    private static bool HasOpenInvite(string email, string role, string? section, string? subject) =>
        Invitations.Values.Any(invite =>
            StatusOf(invite) == "pending"
            && string.Equals(invite.Email, email, StringComparison.OrdinalIgnoreCase)
            && string.Equals(invite.Role, role, StringComparison.OrdinalIgnoreCase)
            && string.Equals(invite.Section ?? string.Empty, section ?? string.Empty, StringComparison.OrdinalIgnoreCase)
            && string.Equals(invite.Subject ?? string.Empty, subject ?? string.Empty, StringComparison.OrdinalIgnoreCase));

    private static Invitation? FindPending(string? rawToken)
    {
        if (string.IsNullOrWhiteSpace(rawToken)) return null;
        var hash = Hash(rawToken.Trim());
        var invite = Invitations.Values.FirstOrDefault(item => string.Equals(item.TokenHash, hash, StringComparison.OrdinalIgnoreCase));
        if (invite is null || StatusOf(invite) != "pending") return null;
        return invite;
    }

    private static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}

internal sealed class Invitation
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string TokenHash { get; set; } = string.Empty;
    public string InvitedByEmail { get; set; } = string.Empty;
    public string InvitedByName { get; set; } = string.Empty;
    public string? Section { get; set; }
    public string? Subject { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? AcceptedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

internal sealed record InvitationIssue(string Id, string RawToken, Invitation Invite);

public sealed class StoredInvite
{
    public string Id { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string TokenHash { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string InvitedByEmail { get; set; } = string.Empty;
    public string InvitedByName { get; set; } = string.Empty;
    public string? Section { get; set; }
    public string? Subject { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? AcceptedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}
