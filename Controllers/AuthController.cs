using System.Text.Json;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;
using Room_Radar_App.Models;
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
            ["r.bautista@pup.edu.ph"] = ("systemadmin", "SYSTEM ADMINISTRATOR", "R. Bautista · System Administrator", "/Utility/Dashboard"),
            ["d.reyes@pup.edu.ph"] = ("professor", "PROFESSOR", "Prof. D. Reyes", "/Instructor/Dashboard"),
            ["j.navarro@pup.edu.ph"] = ("professor", "PROFESSOR", "Prof. J. Navarro", "/Instructor/Dashboard"),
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

    [HttpGet]
    public IActionResult Register()
    {
        TempData["Notice"] = "RoomRadar accounts are created from an invitation. Sign in if you already have one.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel input)
    {
        TempData["Notice"] = "RoomRadar accounts are created from an invitation. Sign in if you already have one.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Invite(string? token)
    {
        if (!InvitationRegistry.TryGet(token, out var invite) || invite is null)
            return View("Invite", new AuthInviteViewModel { Token = token ?? string.Empty, Step = 0 });
        return View("Invite", InviteForm(token!, invite));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Invite(AuthInviteViewModel input, CancellationToken cancellationToken)
    {
        if (!InvitationRegistry.TryGet(input.Token, out var invite) || invite is null)
        {
            ModelState.AddModelError(string.Empty, "This invitation is invalid, expired, revoked, or already used.");
            input.Step = 0;
            return View(input);
        }

        var form = InviteForm(input.Token, invite);
        form.DisplayName = input.DisplayName;
        if (string.IsNullOrWhiteSpace(input.DisplayName) || input.DisplayName.Trim().Length < 2)
            ModelState.AddModelError(nameof(input.DisplayName), "Enter the name to show in RoomRadar.");
        if (string.IsNullOrWhiteSpace(input.Password) || input.Password.Length < 8)
            ModelState.AddModelError(nameof(input.Password), "Use a password of at least 8 characters.");
        if (!string.Equals(input.Password, input.ConfirmPassword, StringComparison.Ordinal))
            ModelState.AddModelError(nameof(input.ConfirmPassword), "The passwords do not match.");
        if (!ModelState.IsValid) return View(form);

        var created = await _accounts.CreateInvitedAccountAsync(invite.Email, input.DisplayName, input.Password, invite.Role, cancellationToken);
        if (created.Outcome == "rejected")
        {
            ModelState.AddModelError(string.Empty, created.Message);
            return View(form);
        }

        if (!InvitationRegistry.Consume(input.Token, out invite) || invite is null)
        {
            ModelState.AddModelError(string.Empty, "This invitation has already been used or expired.");
            form.Step = 0;
            return View(form);
        }

        if (invite.Role == "beadle")
            PlaceholderFloorData.ActivateBeadleInvite(invite.Email, invite.Section, invite.Subject, input.DisplayName.Trim());

        TempData["Success"] = created.Outcome == "same-role"
            ? "This email already has an account. Sign in with it. The invitation is now closed."
            : "Invitation accepted. You can now sign in with your personal email.";
        return RedirectToAction(nameof(Login));
    }

    private static AuthInviteViewModel InviteForm(string token, Invitation invite) => new()
    {
        Token = token,
        Email = invite.Email,
        Role = invite.Role,
        RoleLabel = invite.Role switch
        {
            "utility" => "Utility",
            "beadle" => "Beadle",
            _ => "Professor"
        },
        Section = invite.Section,
        Subject = invite.Subject,
        Step = 1
    };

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
                Badge = StaffSession.BadgeFor(user.Role),
                DisplayName = user.DisplayName,
                TargetUrl = StaffSession.HomeFor(user.Role),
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
                Badge = StaffSession.BadgeFor(user.Role),
                DisplayName = user.DisplayName,
                TargetUrl = StaffSession.HomeFor(user.Role),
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
