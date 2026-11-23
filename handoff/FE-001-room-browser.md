# FE-001: Public room browser

**Status:** Proposed; pending team priority and design/API agreement. Derived from RoomRadar FSD v0.1.

## Outcome

Let a student browse the in-scope rooms and understand which are Available or In Use, without signing in.

## Scope

- Render the room inventory returned by the agreed backend contract.
- Show each room's current status and, when In Use, the professor, year/section, subject, and time range supplied by that contract.
- Include loading, empty, and recoverable error states. Follow Harvey's approved responsive and accessible design when available.

## Acceptance criteria to confirm

- The team approves the room list fields, sort order, and refresh behavior.
- Status and schedule details match the agreed timezone, time boundaries, and maintenance precedence.
- Public browsing works without authentication and does not expose fields beyond the approved student view.
- Loading, empty, and error states are represented in the approved design.

## Dependencies

- BE-001 and the agreed `docs/api-contract.md`.
- Confirmed room inventory and source data.
- Approved UI flow/design from Harvey.

## Handoff evidence

Record the implemented route/view, supported states, and verification evidence in the implementation plan when work begins. No frontend stack or route is prescribed because the repository has not selected one.
