# FE-002: Sign-in and session

**Status:** Placeholder; Must requirements are current-release scope. FR-005 twelve-hour sessions are Should/future scope.

## Feature

Build the professor, beadle, and utility-personnel sign-in flow: email/password followed by a code sent to the registered PUP email. Represent code entry, invalid/expired states, and signed-in session state. The FSD specifies a 5-to-10-minute code lifetime and a maximum of three failed entries per code; after three failures the code is invalidated, but the account is not locked. Twelve-hour session expiry is Should/future scope.

## Acceptance placeholders

- [ ] Approved flow, code expiry, attempt limit, resend behavior, and account approval states.
- [ ] Clearly distinguish invalidated code from a locked account; allow a new code request under agreed rate limits.
- [ ] Accessible email/code forms and loading, error, expired, and success states.
- [ ] Session persistence and sign-out behavior match the agreed contract.

**Depends on:** BE-002, approved design, confirmed authentication policy. No frontend stack or route selected.
