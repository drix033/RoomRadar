# BE-003: Professor schedule management API

**Status:** Placeholder; proposal-derived and pending confirmation.

## Feature

Support authorized professors managing their own class schedules, with server-side ownership checks and agreed validation.

## Acceptance placeholders

- [ ] Define schedule data fields, recurrence, boundaries, and create/update/delete semantics.
- [ ] Reject writes by a professor to another professor's schedules.
- [ ] Reject room/time conflicts according to the confirmed overlap rule.
- [ ] Specify validation and conflict responses in the shared API contract.

**Depends on:** BE-002 and confirmed schedule model/time rules. Does not depend on BE-004; assignment authorization consumes the schedule/subject model.
