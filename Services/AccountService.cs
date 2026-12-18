using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using RoomRadar.Data;
using RoomRadar.Models;

namespace RoomRadar.Services;

public class AccountService
{
    public const string DemoCode = "482901";

    private readonly AppDbContext _db;
    private readonly IEmailSender _email;

    public AccountService(AppDbContext db, IEmailSender email)
    {
        _db = db;
        _email = email;
    }

    public async Task EnsureDemoUsersAsync(CancellationToken cancellationToken = default)
    {
        var demos = new (string Email, string Name, string Role)[]
        {
            ("r.bautista@pup.edu.ph", "R. Bautista · System Administrator", "systemadmin"),
            ("l.santos@pup.edu.ph", "L. Santos · Utility", "utility"),
            ("d.reyes@pup.edu.ph", "Prof. D. Reyes", "professor"),
            ("j.navarro@pup.edu.ph", "Prof. J. Navarro", "professor"),
            ("maria.lopez@iskolarngbayan.pup.edu.ph", "Maria Lopez · BSIT31D", "beadle")
        };

        foreach (var demo in demos)
        {
            if (await _db.Users.AnyAsync(user => user.Email == demo.Email, cancellationToken)) continue;
            _db.Users.Add(new AppUser
            {
                Email = demo.Email,
                DisplayName = demo.Name,
                Role = demo.Role,
                PasswordHash = PasswordHasher.Hash("test1234"),
                IsActive = true,
                IsDemo = true
            });
        }

        var seededAdmin = await _db.Users.FirstOrDefaultAsync(user => user.Email == "r.bautista@pup.edu.ph", cancellationToken);
        if (seededAdmin is { IsDemo: true, Role: "utility" })
        {
            seededAdmin.Role = "systemadmin";
            seededAdmin.DisplayName = "R. Bautista · System Administrator";
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<(string Outcome, string Message)> CreateInvitedAccountAsync(
        string email,
        string displayName,
        string password,
        string role,
        CancellationToken cancellationToken = default)
    {
        email = email.Trim().ToLowerInvariant();
        displayName = displayName.Trim();
        role = role.Trim().ToLowerInvariant();
        if (role is not ("utility" or "professor" or "beadle"))
            return ("rejected", "This invitation does not grant an account.");
        if (displayName.Length < 2)
            return ("rejected", "Enter the name to show in RoomRadar.");
        if (password.Length < 8)
            return ("rejected", "Use a password of at least 8 characters.");

        var existing = await _db.Users.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
        if (existing is not null)
        {
            return string.Equals(existing.Role, role, StringComparison.OrdinalIgnoreCase)
                ? ("same-role", "This email already has a RoomRadar account. Sign in with it.")
                : ("rejected", "This email already has a RoomRadar account with a different role.");
        }

        _db.Users.Add(new AppUser
        {
            Email = email,
            DisplayName = displayName,
            Role = role,
            PasswordHash = PasswordHasher.Hash(password),
            IsActive = true,
            IsDemo = false
        });
        _db.ChangeLogs.Add(new ChangeLog
        {
            ActorEmail = email,
            ActorName = displayName,
            Area = "account",
            Summary = $"Accepted a {role} invitation.",
            OldValue = "invited",
            NewValue = "active"
        });
        await _db.SaveChangesAsync(cancellationToken);
        return ("created", "Account created. Sign in with your email to receive a verification code.");
    }

    public async Task<(bool Ok, string Message)> RegisterAsync(string email, string password, string displayName, string role, CancellationToken cancellationToken = default)
    {
        email = email.Trim().ToLowerInvariant();
        displayName = displayName.Trim();
        role = role.Trim().ToLowerInvariant();
        if (!email.Contains('@') || email.StartsWith('@') || email.EndsWith('@'))
            return (false, "Enter a personal email address.");
        if (password.Length < 8)
            return (false, "Use a password of at least 8 characters.");
        if (displayName.Length < 2)
            return (false, "Enter the name to show in RoomRadar.");
        if (role is not ("professor" or "beadle" or "utility"))
            return (false, "Choose professor, beadle, or utility.");
        if (await _db.Users.AnyAsync(user => user.Email == email, cancellationToken))
            return (false, "An account with that email already exists.");

        var activeUtility = await _db.Users.AnyAsync(user => user.Role == "utility" && user.IsActive, cancellationToken);
        var active = role switch
        {
            "professor" => false,
            "utility" => !activeUtility,
            _ => true
        };

        _db.Users.Add(new AppUser
        {
            Email = email,
            DisplayName = displayName,
            Role = role,
            PasswordHash = PasswordHasher.Hash(password),
            IsActive = active,
            IsDemo = false
        });
        await _db.SaveChangesAsync(cancellationToken);

        if (role == "professor")
            return (true, "Account created. A utility admin must approve it before you can sign in.");
        if (role == "utility" && !active)
            return (true, "Account created. A main utility admin or a representative must approve it before you can sign in.");
        return (true, "Account created. Sign in with your email to receive a verification code.");
    }

    public async Task<(bool Ok, string Message, string? Code)> BeginSignInAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        email = email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(item => item.Email == email, cancellationToken);
        if (user is null) return (false, "missing", null);
        if (user.IsRejected) return (false, "This account was declined.", null);
        if (!user.IsActive) return (false, "This account is not active.", null);
        if (!PasswordHasher.Verify(password, user.PasswordHash)) return (false, "The email or password is incorrect.", null);

        var issued = await IssueCodeAsync(user, "signin", cancellationToken);
        return issued;
    }

    public async Task<(bool Ok, string Message, string? Code)> ResendCodeAsync(string email, CancellationToken cancellationToken = default)
    {
        email = email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(item => item.Email == email, cancellationToken);
        if (user is null) return (false, "missing", null);
        if (user.IsRejected) return (false, "This account was declined.", null);
        if (!user.IsActive) return (false, "This account is not active.", null);
        return await IssueCodeAsync(user, "signin", cancellationToken);
    }

    public async Task<(bool Ok, string Message, string? Code)> RequestPasswordResetAsync(string email, CancellationToken cancellationToken = default)
    {
        email = email.Trim().ToLowerInvariant();
        if (!email.Contains('@') || email.StartsWith('@') || email.EndsWith('@'))
            return (false, "Enter a personal email address.", null);

        var user = await _db.Users.FirstOrDefaultAsync(item => item.Email == email, cancellationToken);
        if (user is null) return (false, "No RoomRadar account uses that email.", null);
        if (user.IsRejected) return (false, "This account was declined.", null);
        return await IssueCodeAsync(user, "reset", cancellationToken);
    }

    public async Task<(bool Ok, string Message, int Remaining)> ResetPasswordAsync(string email, string code, string password, CancellationToken cancellationToken = default)
    {
        var check = await VerifyCodeAsync(email, code, "reset", cancellationToken);
        if (!check.Ok) return check;

        email = email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(item => item.Email == email, cancellationToken);
        if (user is null || user.IsRejected) return (false, "No RoomRadar account uses that email.", 0);

        user.PasswordHash = PasswordHasher.Hash(password);
        _db.ChangeLogs.Add(new ChangeLog
        {
            ActorEmail = user.Email,
            ActorName = user.DisplayName,
            Area = "account",
            Summary = $"Password reset for {user.Email}.",
            OldValue = "password",
            NewValue = "reset"
        });
        await _db.SaveChangesAsync(cancellationToken);
        return (true, "Password updated. Sign in with the new password.", 3);
    }

    private async Task<(bool Ok, string Message, string? Code)> IssueCodeAsync(AppUser user, string purpose, CancellationToken cancellationToken)
    {
        var email = user.Email;
        var code = user.IsDemo ? DemoCode : RandomCode();
        var stale = await _db.LoginCodes.Where(item => item.Email == email && item.Purpose == purpose && !item.Used).ToListAsync(cancellationToken);
        _db.LoginCodes.RemoveRange(stale);
        _db.LoginCodes.Add(new LoginCode
        {
            Email = email,
            Purpose = purpose,
            CodeHash = PasswordHasher.Hash(code),
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(10)
        });
        await _db.SaveChangesAsync(cancellationToken);

        if (user.IsDemo)
            return (true, "sent", code);

        var subject = purpose == "reset"
            ? "Your RoomRadar password reset code"
            : "Your RoomRadar verification code";
        var body = purpose == "reset" ? ResetMessage(code) : VerificationMessage(code);
        try
        {
            await _email.SendAsync(email, subject, body, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            return (false, ex.Message, null);
        }
        catch (Exception)
        {
            return (false, purpose == "reset"
                ? "The password reset email could not be sent. Check the address and try again."
                : "The verification email could not be sent. Check the address and try again.", null);
        }

        return (true, "sent", null);
    }

    private static string VerificationMessage(string code) =>
        $"""
        Hello,

        Use this code to verify your RoomRadar sign-in:

        {code}

        This code expires in 10 minutes. If you did not try to sign in, you can ignore this email.

        RoomRadar
        """;

    private static string ResetMessage(string code) =>
        $"""
        Hello,

        Use this code to choose a new RoomRadar password:

        {code}

        This code expires in 10 minutes. If you did not ask to reset your password, you can ignore this email.

        RoomRadar
        """;

    public Task<(bool Ok, string Message, int Remaining)> VerifyCodeAsync(string email, string code, CancellationToken cancellationToken = default) =>
        VerifyCodeAsync(email, code, "signin", cancellationToken);

    public async Task<(bool Ok, string Message, int Remaining)> VerifyCodeAsync(string email, string code, string purpose, CancellationToken cancellationToken = default)
    {
        email = email.Trim().ToLowerInvariant();
        var row = await _db.LoginCodes
            .Where(item => item.Email == email && item.Purpose == purpose && !item.Used)
            .OrderByDescending(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (row is null) return (false, "Request a new code.", 0);
        if (row.ExpiresAtUtc < DateTime.UtcNow)
        {
            row.Used = true;
            await _db.SaveChangesAsync(cancellationToken);
            return (false, "That code expired. Sign in again to request a new one.", 0);
        }

        var user = await _db.Users.FirstOrDefaultAsync(item => item.Email == email, cancellationToken);
        var matches = PasswordHasher.Verify(code.Trim(), row.CodeHash) || (user?.IsDemo == true && code.Trim() == DemoCode);
        if (!matches)
        {
            row.FailedAttempts++;
            var left = Math.Max(0, 3 - row.FailedAttempts);
            if (left == 0) row.Used = true;
            await _db.SaveChangesAsync(cancellationToken);
            return (false, left == 0
                ? "Too many incorrect attempts. This code has been invalidated."
                : $"Incorrect code. {left} {(left == 1 ? "attempt" : "attempts")} left.", left);
        }

        row.Used = true;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, "verified", 3);
    }

    public async Task<AppUser?> FindAsync(string email, CancellationToken cancellationToken = default) =>
        await _db.Users.FirstOrDefaultAsync(user => user.Email == email.Trim().ToLowerInvariant(), cancellationToken);

    private static string RandomCode() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
}
