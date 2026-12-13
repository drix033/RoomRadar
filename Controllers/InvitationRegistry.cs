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
}
