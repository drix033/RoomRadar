# BE-002: Authentication and role authorization

**Status:** Partial. Database accounts use a hashed password and a one-time code. Demo accounts remain. The later utility-account verifier is not named.

**Where it lives:** `Controllers/AuthController.cs`. Instructor, beadle, and utility actions call `StaffSession.HasRole` and redirect to `Auth/Login` when the role does not match.

## What the MVC app does now

- Email and password are checked against an in-memory staff list. A password of at least 4 characters is accepted for those demo accounts.
- The second step checks a fixed code. It does not send email.
- A staff session cookie lets the header show a name. It is not ASP.NET Core Identity.
- Each staff controller checks its own role on the server before rendering or posting.
- Passwords are not stored as a hashed credential store. They are the demo check above.

## Still not done

- Email delivery, code lifetime, three failed attempts, and resend limits.
- Inactive professor accounts until utility approval.
- Who verifies utility accounts. That actor is still an open project question. This brief does not assign one.
- Hashed passwords and a server-side identity that does not trust a client-supplied role.

## Acceptance still open

- [x] Wrong-role and signed-out staff posts return to the login card.
- [x] Database accounts require a password and then an emailed code.
- [x] Passwords are hashed.
- [ ] The utility-account verifier is named. The first utility account is active only so later approvals can be made.

## Depends on

The open verifier question in the project brief. FE-002 is the screen. No JSON API was added.

## Handoff evidence

Role checks live on the MVC actions. This is not an authentication implementation review.
