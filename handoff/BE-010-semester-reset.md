# BE-010: Semester schedule clearing

**Status:** The clear deletes the SQL Server schedules the public map reads and releases room locks. Recovery and repeat-post behavior are not decided. This stays Should and future.

**Where it lives:** `UtilityController.ResetSemester`.

## What the MVC app does now

- A utility session is required.
- The post clears the in-memory schedule list, the request list, and room locks in `PlaceholderFloorData`. Faculty invites stay.
- The SQLite schedules that feed the public map are not cleared.
- One audit sentence is added for the current session. It is not a history record of each removed schedule.
- There is no undo and no guard against posting the clear twice.

## Still not done

- Which schedules are in scope, including the SQLite rows.
- Recovery or undo. This brief does not choose one.
- A history record of the clear.
- Partial-failure behavior.

## Acceptance still open

- [x] A utility post clears staff schedules, requests, and room locks.
- [x] The clear also deletes the schedule rows the public map reads.
- [ ] Repeat posts and recovery are specified before this is treated as finished.

## Depends on

BE-002. History, if required, is BE-009. The recovery rule is still open.

## Handoff evidence

`PlaceholderFloorData` reset method. Public SQLite data is untouched.
