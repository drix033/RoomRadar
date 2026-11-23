# BE-002: Authentication and role authorization

**Status:** Placeholder; Must requirements are current-release scope. FR-005 twelve-hour sessions are Should/future scope.

## Feature

Authenticate professors, beadles, and utility personnel with email/password followed by a verification code sent to their registered PUP email, and authorize actions by role. The FSD specifies a 5-to-10-minute code lifetime and at most three failed entries per code; the third failure invalidates that code without locking the account. Twelve-hour session expiry is Should/future scope.

## Acceptance placeholders

- [ ] Confirm identity source, email delivery provider, exact code lifetime, and resend/rate limits.
- [ ] Never store passwords in plain text; use a suitable password hashing mechanism and verify it in implementation review.
- [ ] Keep professor accounts inactive until utility approval; define the system-administrator identity and verification flow for utility accounts.
- [ ] Enforce permissions on the server for every protected action.
- [ ] Define expired/invalid code and unauthorized response behavior; do not lock the account after three wrong code entries.
- [ ] Do not treat client-supplied role or user identifiers as trusted authority.

**Depends on:** role/identity policy, stack and deployment choices, shared API contract.
