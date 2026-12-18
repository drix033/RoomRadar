using System.Net;

namespace RoomRadar.Services;

public static class InvitationMail
{
    public static (string Subject, string Body) Compose(
        string role,
        string inviterName,
        string acceptUrl,
        DateTimeOffset expiresAtUtc,
        string? section = null,
        string? subject = null)
    {
        var roleLabel = role switch
        {
            "utility" => "Utility",
            "beadle" => "Beadle",
            _ => "Professor"
        };
        var expires = TimeZoneInfo.ConvertTime(expiresAtUtc, Manila).ToString("MMMM d, yyyy 'at' h:mm tt");
        var classLine = role == "beadle" && !string.IsNullOrWhiteSpace(section)
            ? $"<p style=\"margin:0 0 16px\">This invitation is for <strong>{Encode(section)} · {Encode(subject)}</strong>.</p>"
            : string.Empty;
        var who = string.IsNullOrWhiteSpace(inviterName) ? "A RoomRadar administrator" : Encode(inviterName);
        var body = $"""
            <div style="font-family:Poppins,Segoe UI,sans-serif;color:#1f1a17;line-height:1.5">
              <p style="margin:0 0 8px;font-size:13px;letter-spacing:.08em;text-transform:uppercase;color:#8a3a3a">RoomRadar</p>
              <h1 style="margin:0 0 12px;font-size:22px">Create your account</h1>
              <p style="margin:0 0 12px">{who} invited you to join RoomRadar as a <strong>{roleLabel}</strong>.</p>
              {classLine}
              <p style="margin:0 0 20px">
                <a href="{Encode(acceptUrl)}" style="display:inline-block;background:#8a2432;color:#fff;text-decoration:none;padding:12px 20px;border-radius:999px;font-weight:700">Create your account</a>
              </p>
              <p style="margin:0 0 12px">This invitation expires on {expires} (Asia/Manila). After that, the link cannot be used.</p>
              <p style="margin:0 0 4px">If the button does not open, copy this address into your browser:</p>
              <p style="margin:0;word-break:break-all">{Encode(acceptUrl)}</p>
            </div>
            """;
        return ($"Your RoomRadar invitation as {roleLabel}", body);
    }

    private static readonly TimeZoneInfo Manila = TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila");

    private static string Encode(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);
}
