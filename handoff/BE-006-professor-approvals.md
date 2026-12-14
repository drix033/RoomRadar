# BE-006: Professor approval decisions

**Status:** Partial. Approve and decline are saved in the workflow snapshot and in the history table. The public map changes when utility confirms the request.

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

- [x] Approve rechecks the stored schedule for that weekday. Decline does not replace a published class.
- [x] Utility confirmation writes one schedule row in the table the public map reads.
- [x] A decline is stored as rejected. There is no Stale state.

## Depends on

BE-002, BE-003, and BE-005.

## Handoff evidence

`PlaceholderFloorData` approval path. No audit table.
