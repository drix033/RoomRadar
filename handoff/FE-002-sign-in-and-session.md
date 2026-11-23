# FE-002: Sign-in and session

**Status:** Placeholder; proposal-derived and pending confirmation.

## Feature

Build the professor and utility-personnel sign-in flow using a code sent to a registered PUP email. Represent code entry, invalid/expired/locked states, and signed-in session state. The FSD mentions short-lived codes, limited attempts, and a 12-hour session; exact rules and provider remain open.

## Acceptance placeholders

- [ ] Approved flow, code expiry, attempt limit, resend behavior, and session lifetime.
- [ ] Accessible email/code forms and loading, error, expired, and success states.
- [ ] Session persistence and sign-out behavior match the agreed contract.

**Depends on:** BE-002, approved design, confirmed authentication policy. No frontend stack or route selected.
