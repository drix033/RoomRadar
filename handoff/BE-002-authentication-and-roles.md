# BE-002: Authentication and role authorization

**Status:** Not started as a real auth system. A demo session cookie is all that exists. FR-005 twelve-hour sessions stay Should and future.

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
- [ ] The FSD password-then-email-code policy is enforced.
- [ ] Passwords are hashed, and the utility-account verifier is named.

## Depends on

The open verifier question in the project brief. FE-002 is the screen. No JSON API was added.

## Handoff evidence

Role checks live on the MVC actions. This is not an authentication implementation review.
