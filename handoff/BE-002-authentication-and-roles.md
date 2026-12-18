# BE-002: Authentication and role authorization

**Status:** Partial. Database accounts use a hashed password and a one-time code. Demo accounts remain. New accounts are created only from an invitation.

**Where it lives:** `Controllers/AuthController.cs`. Instructor, beadle, and utility actions call `StaffSession.HasRole` and redirect to `Auth/Login` when the role does not match.

## What the MVC app does now

- Database accounts check a hashed password, then a one-time code. A real account is emailed the code. The database keeps a note that the message was sent and does not store the code again.
- A missing database user can still use the demo directory and the development code.
- A staff session cookie lets the header show a name. It is not ASP.NET Core Identity.
- Each staff controller checks its own role on the server before rendering or posting.
- There is no public registration. The seeded `r.bautista@pup.edu.ph` account is the System Administrator. That account invites utility personnel. A utility account invites professors. A professor invites a beadle for one class. The invitation lasts 7 days, and the raw token is not stored.
- Forgot password stores a separate reset code. It expires in 10 minutes, allows 3 tries, and replaces the password hash only after the code matches. The reset code cannot be used as a sign-in code.

## Still not done

- A session ends after 6 hours. New accounts are active when the invitation is accepted. There is no account-approval queue.

## Acceptance still open

- [x] Wrong-role and signed-out staff posts return to the login card.
- [x] Database accounts require a password and then an emailed code.
- [x] Passwords are hashed.
- [x] Public registration is closed. The system administrator invites utility personnel, and a utility account invites professors.
- [x] A password reset uses a separate hashed code and writes a history row without storing the new password.

## Depends on

The open verifier question in the project brief. FE-002 is the screen. No JSON API was added.

## Handoff evidence

Role checks live on the MVC actions. This is not an authentication implementation review.
