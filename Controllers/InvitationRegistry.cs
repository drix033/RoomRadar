using System.Collections.Concurrent;

namespace Room_Radar_App.Controllers;

internal static class InvitationRegistry
{
    private static readonly ConcurrentDictionary<string, Invitation> Invitations = new(StringComparer.Ordinal);
    public static string Create(string email, string role, string displayName)
    {
        var token = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));
        Invitations[token] = new Invitation(email, role, displayName, DateTimeOffset.UtcNow.AddDays(7));
        return token;
    }

    public static bool TryGet(string token, out Invitation? invite)
    {
        if (Invitations.TryGetValue(token, out invite) && invite.ExpiresAt > DateTimeOffset.UtcNow) return true;
        invite = null;
        return false;
    }

    public static bool Consume(string token, out Invitation? invite)
    {
        if (Invitations.TryRemove(token, out invite) && invite.ExpiresAt > DateTimeOffset.UtcNow) return true;
        invite = null;
        return false;
    }

    internal sealed record Invitation(string Email, string Role, string DisplayName, DateTimeOffset ExpiresAt);

    public static List<StoredInvite> Export() =>
        Invitations.Select(pair => new StoredInvite
        {
            Token = pair.Key,
            Email = pair.Value.Email,
            Role = pair.Value.Role,
            DisplayName = pair.Value.DisplayName,
            ExpiresAt = pair.Value.ExpiresAt
        }).ToList();

    public static void Import(IEnumerable<StoredInvite>? invites)
    {
        Invitations.Clear();
        if (invites is null) return;
        foreach (var invite in invites)
        {
            if (string.IsNullOrWhiteSpace(invite.Token) || invite.ExpiresAt <= DateTimeOffset.UtcNow) continue;
            Invitations[invite.Token] = new Invitation(invite.Email, invite.Role, invite.DisplayName, invite.ExpiresAt);
        }
    }
}

public sealed class StoredInvite
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
}
