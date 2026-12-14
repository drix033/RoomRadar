# BE-002: Authentication and role authorization

**Status:** Partial. Database accounts use a hashed password and a one-time code. Demo accounts remain. The later utility-account verifier is not named.

**Where it lives:** `Controllers/AuthController.cs`. Instructor, beadle, and utility actions call `StaffSession.HasRole` and redirect to `Auth/Login` when the role does not match.

## What the MVC app does now

- Database accounts check a hashed password, then a one-time code stored in the outbox.
- A missing database user can still use the demo directory and the development code.
- A staff session cookie lets the header show a name. It is not ASP.NET Core Identity.
- Each staff controller checks its own role on the server before rendering or posting.
- A new professor stays inactive until utility approval. The first utility account is active.

## Still not done

- Who verifies utility accounts created after the first one. This brief does not name that person.
- Session lifetime beyond the staff cookie. Twelve-hour sessions stay future.

## Acceptance still open

- [x] Wrong-role and signed-out staff posts return to the login card.
- [x] Database accounts require a password and then an emailed code.
- [x] Passwords are hashed.
- [ ] The utility-account verifier is named. The first utility account is active only so later approvals can be made.

## Depends on

The open verifier question in the project brief. FE-002 is the screen. No JSON API was added.

## Handoff evidence

Role checks live on the MVC actions. This is not an authentication implementation review.
