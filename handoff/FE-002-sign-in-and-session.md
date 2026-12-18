# FE-002: Sign-in and session

**Status:** Layout accepted. Password then email code is enforced for database accounts. A signed-in session lasts at most 6 hours.

**Where it lives:** `Auth/Login` and `Auth/Verify2FA`, in `Views/Auth/Login.cshtml`. Sign-out is `Auth/Logout`. The header menu reads the staff session cookie.

## What the MVC app does now

- Step 1 asks for a personal email address and a password. Errors use the alert above the form.
- There is no public registration link. Accounts are created from an invitation.
- Demo buttons submit the system administrator, utility, two professors, and beadle roles. The professors are Prof. D. Reyes and Prof. J. Navarro.
- Step 2 asks for a 6-digit code, shows a countdown, and names the pending person.
- Forgot password asks for the same personal email, sends a separate 10-minute code, and then saves a new password of at least 8 characters. Demo accounts show that code on the reset screen. A declined account cannot reset.
- A signed-out visit to a staff workspace, or a visit by the wrong role, returns to this card. The public map stays open.
- There is no skeleton and no separate permission page.

## Still not done

- A real account receives the 6-digit code by email. Demo accounts still show the code on the verify screen. Mail is sent when Mail:Host, FromAddress, Username, and Password are set. The password stays out of the project files.

## Acceptance still open

- [x] The two-step card and the login redirect exist.
- [x] The code expires in 10 minutes, allows 3 attempts, can be resent, and an inactive account is told it is not active.
- [x] Sign-out clears the staff cookie. The session ends after 6 hours.
- [x] Forgot password uses its own emailed code and does not sign the person in until they enter the new password.

## Depends on

BE-002. The visual states are in the design brief.

## Handoff evidence

`AuthController` signs in database accounts with a hashed password and a 10-minute code. Demo accounts still use the development path.
