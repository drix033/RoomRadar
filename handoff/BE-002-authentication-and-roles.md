# BE-002: Authentication and role authorization

**Status:** Placeholder; proposal-derived and pending confirmation.

## Feature

Authenticate professors and utility personnel through the approved PUP email code flow, enforce the agreed session policy, and authorize professor, beadle, and utility-personnel actions by role. The proposal describes a short-lived code, limited attempts, and 12-hour session.

## Acceptance placeholders

- [ ] Confirm identity source, email delivery provider, code lifetime, attempt/rate limits, and session lifetime.
- [ ] Enforce permissions on the server for every protected action.
- [ ] Define expired/invalid/locked session and unauthorized response behavior.
- [ ] Do not treat client-supplied role or user identifiers as trusted authority.

**Depends on:** role/identity policy, stack and deployment choices, shared API contract.
