using Room_Radar_App.Controllers;

namespace RoomRadar.Tests;

public class InvitationRegistryTests
{
    public InvitationRegistryTests()
    {
        InvitationRegistry.Import(null);
    }

    [Theory]
    [InlineData("systemadmin", "utility", true)]
    [InlineData("utility", "professor", true)]
    [InlineData("professor", "beadle", true)]
    [InlineData("utility", "utility", false)]
    [InlineData("utility", "beadle", false)]
    [InlineData("systemadmin", "professor", false)]
    [InlineData("systemadmin", "beadle", false)]
    [InlineData("professor", "professor", false)]
    [InlineData("professor", "utility", false)]
    [InlineData("beadle", "beadle", false)]
    [InlineData("beadle", "professor", false)]
    public void Only_the_parent_role_can_invite_the_next_role(string actor, string target, bool allowed)
    {
        Assert.Equal(allowed, InvitationRegistry.CanInvite(actor, target));
    }

    [Fact]
    public void A_token_works_once_and_is_not_stored_in_plain_text()
    {
        var issued = InvitationRegistry.Create("new.professor@example.com", "professor", "utility@example.com", "Utility Admin");
        Assert.NotNull(issued);
        var stored = Assert.Single(InvitationRegistry.Export());
        Assert.NotEqual(issued!.RawToken, stored.TokenHash);
        Assert.True(string.IsNullOrEmpty(stored.Token));

        Assert.True(InvitationRegistry.TryGet(issued.RawToken, out var invite));
        Assert.Equal("professor", invite!.Role);
        Assert.Equal("new.professor@example.com", invite.Email);

        Assert.True(InvitationRegistry.Consume(issued.RawToken, out _));
        Assert.False(InvitationRegistry.TryGet(issued.RawToken, out _));
        Assert.False(InvitationRegistry.Consume(issued.RawToken, out _));
    }

    [Fact]
    public void Expired_revoked_and_foreign_invitations_are_rejected()
    {
        var issued = InvitationRegistry.Create("beadle@example.com", "beadle", "prof@example.com", "Prof. Reyes", "BSIT31D", "Web Development");
        Assert.NotNull(issued);
        issued!.Invite.ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-1);
        Assert.False(InvitationRegistry.TryGet(issued.RawToken, out _));

        var open = InvitationRegistry.Create("utility@example.com", "utility", "admin@example.com", "R. Bautista");
        Assert.NotNull(open);
        Assert.False(InvitationRegistry.Revoke(open!.Id, "someone-else@example.com"));
        Assert.True(InvitationRegistry.Revoke(open.Id, "admin@example.com"));
        Assert.False(InvitationRegistry.TryGet(open.RawToken, out _));
    }
}
