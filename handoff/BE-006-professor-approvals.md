# BE-006: Professor approval decisions

**Status:** Not started as persistent decisions. Approve and decline update the in-memory lists.

**Where it lives:** `InstructorController.ApproveRequest` and `DeclineRequest`.

## What the MVC app does now

- A professor session is required.
- Approve rechecks the chosen option with the in-memory overlap and maintenance rules before applying it.
- Decline removes the request and leaves the active in-memory schedule as it was.
- A request can be approved or declined once because it leaves the pending list. There is no second stale path.
- The decision is not written to the SQLite schedule table or to a history table.

## Still not done

- A rule that only the professor for that subject can decide, once accounts are real.
- A recorded rejection, which BE-009 still has to store.
- Restart-safe state.

## Acceptance still open

- [x] In-memory approve rechecks conflicts. In-memory decline does not replace the active schedule.
- [ ] The decision is stored once and applied to the same tables the public map reads.
- [ ] Rejection is recorded without a Stale state.

## Depends on

BE-002, BE-003, and BE-005.

## Handoff evidence

`PlaceholderFloorData` approval path. No audit table.
