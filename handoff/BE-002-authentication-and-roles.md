# BE-002: Authentication and role authorization

**Status:** Partial. Database accounts use a hashed password and a one-time code. Demo accounts remain. A main utility admin or a representative approves a later utility account.

**Where it lives:** `Controllers/AuthController.cs`. Instructor, beadle, and utility actions call `StaffSession.HasRole` and redirect to `Auth/Login` when the role does not match.

## What the MVC app does now

- Database accounts check a hashed password, then a one-time code. A real account is emailed the code. The database keeps a note that the message was sent and does not store the code again.
- A missing database user can still use the demo directory and the development code.
- A staff session cookie lets the header show a name. It is not ASP.NET Core Identity.
- Each staff controller checks its own role on the server before rendering or posting.
- A new professor stays inactive until utility approval. The first utility account is active.
- Forgot password stores a separate reset code. It expires in 10 minutes, allows 3 tries, and replaces the password hash only after the code matches. The reset code cannot be used as a sign-in code.

## Still not done

- Nothing further on the session cap or the utility verifier. A session ends after 6 hours. A main utility admin or a representative approves a later utility account.

## Acceptance still open

- [x] Wrong-role and signed-out staff posts return to the login card.
- [x] Database accounts require a password and then an emailed code.
- [x] Passwords are hashed.
- [x] A later utility account stays inactive until a main utility admin or a representative approves it. The first utility account is active.
- [x] A password reset uses a separate hashed code and writes a history row without storing the new password.

## Depends on

The open verifier question in the project brief. FE-002 is the screen. No JSON API was added.

## Handoff evidence

Role checks live on the MVC actions. This is not an authentication implementation review.
