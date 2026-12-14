# BE-006: Professor approval decisions

**Status:** Partial. Approve and decline are saved in the workflow snapshot and in the history table. The public map changes when utility confirms the request.

**Where it lives:** `InstructorController.ApproveRequest` and `DeclineRequest`.

## What the MVC app does now

- A professor session is required.
- Approve rechecks the chosen option against the SQL schedule for that weekday before forwarding it to utility.
- Decline removes the request and, when a pending slot was linked, removes that slot. It does not replace a published class.
- A request leaves the pending list after Approve, Decline, or Withdraw. There is no Stale path.
- The decision is written to the history table. The public schedule row is written when utility confirms.

## Still not done

- Nothing further on who may decide. The inbox shows a request only when that professor's schedule carries its section and subject.

## Acceptance still open

- [x] Approve rechecks the stored schedule for that weekday. Decline does not replace a published class.
- [x] Utility confirmation writes one schedule row in the table the public map reads.
- [x] A decline is stored as rejected. There is no Stale state.

## Depends on

BE-002, BE-003, and BE-005.

## Handoff evidence

`InstructorController.ApproveRequest` and `DeclineRequest`, with history through `CampusDatabase.RecordAsync`.
