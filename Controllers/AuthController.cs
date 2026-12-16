using System.Text.Json;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models.ViewModels;
using RoomRadar.Services;

namespace Room_Radar_App.Controllers;

/// <summary>Handles staff sign-in, verification, invitations, and sign-out.</summary>
public class AuthController : Controller
{
    private readonly AccountService _accounts;
    private readonly IWebHostEnvironment _environment;

    public AuthController(AccountService accounts, IWebHostEnvironment environment)
    {
        _accounts = accounts;
        _environment = environment;
    }

    public const string StaffSessionCookie = "rr_staff_session";
    private const string Pending2FaCookie = "rr_pending_2fa";
    private const string VerificationCode = "482901";

    private static readonly ConcurrentDictionary<string, (string Role, string Badge, string DisplayName, string TargetUrl)> StaffDirectory =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["r.bautista@pup.edu.ph"] = ("utility", "UTILITY ADMIN", "R. Bautista · Facilities", "/Utility/Dashboard"),
            ["facilities.admin@pup.edu.ph"] = ("utility", "UTILITY ADMIN", "Facilities Admin", "/Utility/Dashboard"),
            ["d.reyes@pup.edu.ph"] = ("professor", "INSTRUCTOR (INVITE-ASSIGNED)", "Prof. D. Reyes", "/Instructor/Dashboard"),
            ["p.garcia@pup.edu.ph"] = ("professor", "INSTRUCTOR (INVITE-ASSIGNED)", "Prof. P. Garcia", "/Instructor/Dashboard"),
            ["e.villanueva@pup.edu.ph"] = ("professor", "INSTRUCTOR (INVITE-ASSIGNED)", "Prof. E. Villanueva", "/Instructor/Dashboard"),
            ["m.santos@pup.edu.ph"] = ("professor", "INSTRUCTOR (INVITE-ASSIGNED)", "Prof. M. Santos", "/Instructor/Dashboard"),
            ["maria.lopez@iskolarngbayan.pup.edu.ph"] = ("beadle", "BEADLE (INVITE-ASSIGNED)", "Maria Lopez · BSIT31D", "/Beadle/Dashboard"),
            ["juan.cruz@iskolarngbayan.pup.edu.ph"] = ("beadle", "BEADLE (INVITE-ASSIGNED)", "Juan Cruz · BSCS21N", "/Beadle/Dashboard"),
            ["ana.reyes@iskolarngbayan.pup.edu.ph"] = ("beadle", "BEADLE (INVITE-ASSIGNED)", "Ana Reyes · BSCS21N", "/Beadle/Dashboard")
        };

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel { Step = 1 });
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpGet]
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel input, CancellationToken cancellationToken)
    {
        var email = (input.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            ModelState.AddModelError(nameof(ForgotPasswordViewModel.Email), "Enter a valid personal email address.");
            return View(new ForgotPasswordViewModel { Step = 1, Email = email });
        }

        var result = await _accounts.RequestPasswordResetAsync(email, cancellationToken);
        if (!result.Ok)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(new ForgotPasswordViewModel { Step = 1, Email = email });
        }

        var user = await _accounts.FindAsync(email, cancellationToken);
        TempData["Notice"] = user?.IsDemo == true
            ? "A reset code is ready on this screen."
            : $"A 6-digit reset code was sent to {email}.";
        return View(new ForgotPasswordViewModel
        {
            Step = 2,
            Email = email,
            RemainingAttempts = 3,
            DevMailboxCode = user?.IsDemo == true && _environment.IsDevelopment() ? result.Code : null
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendReset(string? email, CancellationToken cancellationToken)
    {
        var lookupEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
        var result = await _accounts.RequestPasswordResetAsync(lookupEmail, cancellationToken);
        if (!result.Ok)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View("ForgotPassword", new ForgotPasswordViewModel { Step = 1, Email = lookupEmail });
        }

        var user = await _accounts.FindAsync(lookupEmail, cancellationToken);
        TempData["Notice"] = user?.IsDemo == true
            ? "A new reset code is ready on this screen."
            : $"A new 6-digit reset code was sent to {lookupEmail}.";
        return View("ForgotPassword", new ForgotPasswordViewModel
        {
            Step = 2,
            Email = lookupEmail,
            RemainingAttempts = 3,
            DevMailboxCode = user?.IsDemo == true && _environment.IsDevelopment() ? result.Code : null
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ForgotPasswordViewModel input, CancellationToken cancellationToken)
    {
        var email = (input.Email ?? string.Empty).Trim().ToLowerInvariant();
        var password = input.Password ?? string.Empty;
        var confirm = input.ConfirmPassword ?? string.Empty;
        var model = new ForgotPasswordViewModel
        {
            Step = 2,
            Email = email,
            Code = input.Code,
            RemainingAttempts = 3
        };

        if (password.Length < 8)
            ModelState.AddModelError(nameof(ForgotPasswordViewModel.Password), "Use a password of at least 8 characters.");
        if (!string.Equals(password, confirm, StringComparison.Ordinal))
            ModelState.AddModelError(nameof(ForgotPasswordViewModel.ConfirmPassword), "Those passwords do not match.");
        if (!ModelState.IsValid)
        {
            var user = await _accounts.FindAsync(email, cancellationToken);
            model.DevMailboxCode = user?.IsDemo == true && _environment.IsDevelopment() ? AccountService.DemoCode : null;
            return View("ForgotPassword", model);
        }

        var result = await _accounts.ResetPasswordAsync(email, input.Code, password, cancellationToken);
        if (!result.Ok)
        {
            model.RemainingAttempts = result.Remaining;
            model.CodeInvalidated = result.Remaining == 0;
            var user = await _accounts.FindAsync(email, cancellationToken);
            model.DevMailboxCode = user?.IsDemo == true && _environment.IsDevelopment() ? AccountService.DemoCode : null;
            ModelState.AddModelError(string.Empty, result.Message);
            return View("ForgotPassword", model);
        }

        TempData["Notice"] = result.Message;
        return RedirectToAction(nameof(Login));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(input);
        var result = await _accounts.RegisterAsync(input.Email, input.Password, input.DisplayName, input.Role, cancellationToken);
        if (!result.Ok)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(input);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Invite(string? token)
    {
        if (string.IsNullOrWhiteSpace(token) || !InvitationRegistry.TryGet(token, out var invite) || invite is null)
            return View("Invite", new AuthInviteViewModel { Token = token ?? string.Empty, Step = 0 });
        return View("Invite", new AuthInviteViewModel { Token = token, Email = invite.Email, Role = invite.Role, DisplayName = invite.DisplayName });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Invite(AuthInviteViewModel input)
    {
        if (!InvitationRegistry.TryGet(input.Token, out var invite) || invite is null)
        {
            ModelState.AddModelError(string.Empty, "This invitation is invalid or expired.");
            input.Step = 0;
            return View(input);
        }
        if (string.Equals(input.Decision, "decline", StringComparison.OrdinalIgnoreCase))
        {
            InvitationRegistry.Consume(input.Token, out _);
            TempData["Notice"] = "The invitation was declined.";
            return RedirectToAction(nameof(Login));
        }
        if (!string.Equals(input.Decision, "accept", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(input.Decision), "Choose whether to accept or decline.");
            input.Step = 1;
            input.Email = invite.Email;
            input.Role = invite.Role;
            return View(input);
        }
        if (string.IsNullOrWhiteSpace(input.DisplayName))
        {
            input.Step = 2;
            input.Email = invite.Email;
            input.Role = invite.Role;
            return View(input);
        }
        if (!InvitationRegistry.Consume(input.Token, out invite) || invite is null)
        {
            ModelState.AddModelError(string.Empty, "This invitation has already been used or expired.");
            input.Step = 0;
            return View(input);
        }

        var displayName = input.DisplayName.Trim();
        var badge = invite.Role switch { "utility" => "UTILITY ADMIN", "beadle" => "BEADLE (INVITE-ASSIGNED)", _ => "INSTRUCTOR (INVITE-ASSIGNED)" };
        var target = invite.Role switch { "utility" => "/Utility/Dashboard", "beadle" => "/Beadle/Dashboard", _ => "/Instructor/Dashboard" };
        StaffDirectory[invite.Email] = (invite.Role, badge, displayName, target);
        TempData["Success"] = "Invitation accepted. You can now sign in with your personal email.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel input, CancellationToken cancellationToken)
    {
        var email = (input.Email ?? string.Empty).Trim().ToLowerInvariant();
        var password = (input.Password ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            ModelState.AddModelError(nameof(LoginViewModel.Email), "Enter a valid personal email address.");
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
        {
            ModelState.AddModelError(nameof(LoginViewModel.Password), "Enter your password (at least 8 characters).");
        }

        if (!ModelState.IsValid)
        {
            input.Step = 1;
            return View(input);
        }

        var account = await _accounts.BeginSignInAsync(email, password, cancellationToken);
        if (account.Message != "missing")
        {
            if (!account.Ok)
            {
                ModelState.AddModelError(string.Empty, account.Message);
                input.Step = 1;
                return View(input);
            }

            var user = await _accounts.FindAsync(email, cancellationToken);
            var pendingAccount = new PendingTwoFactorState
            {
                Email = email,
                Role = user!.Role,
                Badge = user.Role.ToUpperInvariant(),
                DisplayName = user.DisplayName,
                TargetUrl = user.Role switch
                {
                    "utility" => "/Utility/Dashboard",
                    "beadle" => "/Beadle/Dashboard",
                    _ => "/Instructor/Dashboard"
                },
                ExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(10),
                RemainingAttempts = 3,
                DatabaseAccount = true
            };
            WritePendingCookie(pendingAccount);
            ModelState.Clear();
            return View(new LoginViewModel
            {
                Step = 2,
                Email = email,
                PendingRole = pendingAccount.Role,
                PendingRoleBadge = pendingAccount.Badge,
                PendingDisplayName = pendingAccount.DisplayName,
                OtpExpiresInSeconds = 600,
                RemainingAttempts = 3,
                DevMailboxCode = user.IsDemo && _environment.IsDevelopment() ? account.Code : null
            });
        }

        if (!StaffDirectory.TryGetValue(email, out var staff))
        {
            ModelState.AddModelError(nameof(LoginViewModel.Email),
                "This account is not in the invited Staff or Beadle list. Students can browse room availability directly on the Floor Map without signing in.");
            input.Step = 1;
            return View(input);
        }

        var pending = new PendingTwoFactorState
        {
            Email = email,
            Role = staff.Role,
            Badge = staff.Badge,
            DisplayName = staff.DisplayName,
            TargetUrl = staff.TargetUrl,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(10),
            RemainingAttempts = 3
        };

        WritePendingCookie(pending);

        ModelState.Clear();
        return View(new LoginViewModel
        {
            Step = 2,
            Email = email,
            PendingRole = staff.Role,
            PendingRoleBadge = staff.Badge,
            PendingDisplayName = staff.DisplayName,
            OtpExpiresInSeconds = 600,
            RemainingAttempts = 3
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Verify2FA(Verify2FaViewModel input, CancellationToken cancellationToken)
    {
        var pending = ReadPendingCookie();
        if (pending is null)
        {
            ModelState.AddModelError(string.Empty,
                "Your verification session is missing or expired. Please sign in again.");
            return View("Login", new LoginViewModel
            {
                Step = 1,
                Email = input.Email ?? string.Empty
            });
        }

        var remainingSeconds = (int)Math.Max(0, (pending.ExpiresAtUtc - DateTimeOffset.UtcNow).TotalSeconds);
        if (remainingSeconds <= 0)
        {
            Response.Cookies.Delete(Pending2FaCookie);
            ModelState.AddModelError(string.Empty,
                "Your 6-digit verification code expired. Please sign in again to request a new code.");
            return View("Login", new LoginViewModel
            {
                Step = 1,
                Email = pending.Email
            });
        }

        var otp = (input.OtpCode ?? string.Empty).Trim();
        if (!ModelState.IsValid)
        {
            return View("Login", BuildStep2Model(pending, remainingSeconds, otp));
        }

        var codeAccepted = false;
        var attemptsLeft = pending.RemainingAttempts;
        if (pending.DatabaseAccount)
        {
            var check = await _accounts.VerifyCodeAsync(pending.Email, otp, cancellationToken);
            codeAccepted = check.Ok;
            attemptsLeft = check.Remaining;
            if (!check.Ok && attemptsLeft == 0)
            {
                Response.Cookies.Delete(Pending2FaCookie);
                ModelState.AddModelError(nameof(Verify2FaViewModel.OtpCode), check.Message);
                return View("Login", new LoginViewModel
                {
                    Step = 2,
                    Email = pending.Email,
                    PendingRole = pending.Role,
                    PendingRoleBadge = pending.Badge,
                    PendingDisplayName = pending.DisplayName,
                    OtpExpiresInSeconds = 0,
                    RemainingAttempts = 0,
                    CodeInvalidated = true
                });
            }

            if (!check.Ok)
            {
                pending.RemainingAttempts = attemptsLeft;
                WritePendingCookie(pending);
                ModelState.AddModelError(nameof(Verify2FaViewModel.OtpCode), check.Message);
                return View("Login", BuildStep2Model(pending, remainingSeconds, otp));
            }
        }
        else if (string.Equals(otp, VerificationCode, StringComparison.Ordinal))
        {
            codeAccepted = true;
        }

        if (!codeAccepted)
        {
            pending.RemainingAttempts = Math.Max(0, pending.RemainingAttempts - 1);

            if (pending.RemainingAttempts <= 0)
            {
                Response.Cookies.Delete(Pending2FaCookie);
                ModelState.AddModelError(nameof(Verify2FaViewModel.OtpCode),
                    "Too many incorrect attempts. This code has been invalidated; request a new code or sign in again.");
                return View("Login", new LoginViewModel
                {
                    Step = 2,
                    Email = pending.Email,
                    PendingRole = pending.Role,
                    PendingRoleBadge = pending.Badge,
                    PendingDisplayName = pending.DisplayName,
                    OtpExpiresInSeconds = 0,
                    RemainingAttempts = 0,
                    CodeInvalidated = true
                });
            }

            WritePendingCookie(pending);
            ModelState.AddModelError(nameof(Verify2FaViewModel.OtpCode),
                $"Incorrect code. {pending.RemainingAttempts} {(pending.RemainingAttempts == 1 ? "attempt" : "attempts")} left.");
            return View("Login", BuildStep2Model(pending, remainingSeconds, otp));
        }

        Response.Cookies.Delete(Pending2FaCookie);

        var staffPayload = JsonSerializer.Serialize(new StaffSessionInfo
        {
            Email = pending.Email,
            Role = pending.Role,
            DisplayName = pending.DisplayName,
            StartedAtUtc = DateTimeOffset.UtcNow
        });

        Response.Cookies.Append(StaffSessionCookie, staffPayload, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Expires = DateTimeOffset.UtcNow.Add(StaffSession.MaxLength)
        });

        TempData["Notice"] = $"Signed in as {pending.DisplayName}.";
        return LocalRedirect(pending.TargetUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resend2FA(string? email, CancellationToken cancellationToken)
    {
        var lookupEmail = (email ?? ReadPendingCookie()?.Email ?? string.Empty).Trim().ToLowerInvariant();
        var resent = await _accounts.ResendCodeAsync(lookupEmail, cancellationToken);
        if (resent.Ok)
        {
            var user = await _accounts.FindAsync(lookupEmail, cancellationToken);
            var pendingAccount = ReadPendingCookie() ?? new PendingTwoFactorState
            {
                Email = lookupEmail,
                Role = user!.Role,
                Badge = user.Role.ToUpperInvariant(),
                DisplayName = user.DisplayName,
                TargetUrl = user.Role switch
                {
                    "utility" => "/Utility/Dashboard",
                    "beadle" => "/Beadle/Dashboard",
                    _ => "/Instructor/Dashboard"
                },
                ExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(10),
                RemainingAttempts = 3
            };
            pendingAccount.ExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(10);
            pendingAccount.RemainingAttempts = 3;
            WritePendingCookie(pendingAccount);
            TempData["Notice"] = user!.IsDemo
                ? "A new development code is ready on this screen."
                : $"A new 6-digit verification code was sent to {lookupEmail}.";
            var model = BuildStep2Model(pendingAccount, 600, string.Empty);
            model.DevMailboxCode = user.IsDemo && _environment.IsDevelopment() ? resent.Code : null;
            return View("Login", model);
        }

        if (resent.Message != "missing")
        {
            ModelState.AddModelError(string.Empty, resent.Message);
            return View("Login", new LoginViewModel { Step = 1 });
        }

        if (!StaffDirectory.TryGetValue(lookupEmail, out var staff))
        {
            ModelState.AddModelError(string.Empty, "Session expired. Please sign in again.");
            return View("Login", new LoginViewModel { Step = 1 });
        }

        var pending = new PendingTwoFactorState
        {
            Email = lookupEmail,
            Role = staff.Role,
            Badge = staff.Badge,
            DisplayName = staff.DisplayName,
            TargetUrl = staff.TargetUrl,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(10),
            RemainingAttempts = 3
        };

        WritePendingCookie(pending);
        TempData["Notice"] = $"A new 6-digit verification code was sent to {lookupEmail}.";

        return View("Login", BuildStep2Model(pending, 600, string.Empty));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(StaffSessionCookie);
        Response.Cookies.Delete(Pending2FaCookie);
        TempData["Notice"] = "You have been signed out.";
        return RedirectToAction("Index", "Student");
    }

    private static LoginViewModel BuildStep2Model(PendingTwoFactorState pending, int remainingSeconds, string otp)
    {
        return new LoginViewModel
        {
            Step = 2,
            Email = pending.Email,
            PendingRole = pending.Role,
            PendingRoleBadge = pending.Badge,
            PendingDisplayName = pending.DisplayName,
            OtpExpiresInSeconds = remainingSeconds,
            RemainingAttempts = pending.RemainingAttempts,
            OtpCode = otp
        };
    }

    private void WritePendingCookie(PendingTwoFactorState pending)
    {
        var payload = JsonSerializer.Serialize(pending);
        Response.Cookies.Append(Pending2FaCookie, payload, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Expires = pending.ExpiresAtUtc
        });
    }

    private PendingTwoFactorState? ReadPendingCookie()
    {
        if (!Request.Cookies.TryGetValue(Pending2FaCookie, out var raw) || string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<PendingTwoFactorState>(raw);
        }
        catch
        {
            return null;
        }
    }

    public sealed class StaffSessionInfo
    {
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public DateTimeOffset StartedAtUtc { get; set; }
    }

    private sealed class PendingTwoFactorState
    {
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Badge { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string TargetUrl { get; set; } = "/Home/Index";
        public DateTimeOffset ExpiresAtUtc { get; set; }
        public int RemainingAttempts { get; set; } = 3;
        public bool DatabaseAccount { get; set; }
    }
}
