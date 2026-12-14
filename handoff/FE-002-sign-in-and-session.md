# FE-002: Sign-in and session

**Status:** Layout accepted. Password then email code is enforced for database accounts. The session is still the staff cookie. Twelve-hour sessions stay future.

**Where it lives:** `Auth/Login` and `Auth/Verify2FA`, in `Views/Auth/Login.cshtml`. Sign-out is `Auth/Logout`. The header menu reads the staff session cookie.

## What the MVC app does now

- Step 1 asks for a PUP webmail address and a password. Errors use the alert above the form.
- Three demo buttons submit the instructor, utility, and beadle roles.
- Step 2 asks for a 6-digit code, shows a countdown, and names the pending person.
- A signed-out visit to a staff workspace, or a visit by the wrong role, returns to this card. The public map stays open.
- There is no skeleton and no separate permission page.

## Still not done

- The code is not sent to a PUP mailbox.
- Professor accounts are not held until utility approval.
- The FSD code lifetime, three-attempt invalidation, and resend limits are not the rules on this card.
- Twelve-hour expiry is not built.

## Acceptance still open

- [x] The two-step card and the login redirect exist.
- [x] The code expires in 10 minutes, allows 3 attempts, can be resent, and an inactive account is told it is waiting for approval.
- [ ] Sign-out and session persistence match an agreed policy beyond the staff cookie. Twelve-hour sessions stay future.

## Depends on

BE-002. The visual states are in the design brief.

## Handoff evidence

`AuthController` holds the demo directory and the fixed verification code. Do not treat this screen as a verified sign-in.
