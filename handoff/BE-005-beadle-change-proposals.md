# BE-005: Beadle schedule change proposals

**Status:** Not started as persistent proposals. Submit and handover run in memory.

**Where it lives:** `BeadleController.SubmitRequest` and `RequestHandover`.

## What the MVC app does now

- A beadle session is required.
- Submit checks both options with the same in-memory overlap and maintenance checks used by instructor booking.
- The request is stored apart from the active schedule until a professor approves it.
- There is no Stale state. The request remains pending until Approve or Decline.
- Duplicate and withdrawal rules are not defined.

## Still not done

- A check that this beadle is assigned to that subject.
- Persistence, and a defined result when the assignment is removed while the request is pending.

## Acceptance still open

- [x] A beadle post can create a pending in-memory request without changing the active schedule.
- [ ] Assignment is verified on every proposal.
- [ ] Withdrawal and assignment-removed behavior are specified.

## Depends on

BE-002, BE-003, and BE-004.

## Handoff evidence

`PlaceholderFloorData` request list. No proposal table.
