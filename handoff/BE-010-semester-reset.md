# BE-010: Semester schedule clearing

**Status:** The clear deletes the SQL Server schedules the public map reads and releases room locks. Recovery and repeat-post behavior are not decided. This stays Should and future.

**Where it lives:** `UtilityController.ResetSemester`.

## What the MVC app does now

- A utility session is required.
- The post deletes the SQL Server schedules the public map reads and sets rooms back to usable, then clears in-memory schedules, requests, and locks.
- Faculty invites are not part of that clear.
- The clear is recorded in history.
- There is no undo and no separate rule for posting the clear twice. The action was not run on the live database.

## Still not done

- Recovery or undo, and what a repeated post should do. This brief does not choose either.

## Acceptance still open

- [x] A utility post clears staff schedules, requests, and room locks.
- [x] The clear also deletes the schedule rows the public map reads.
- [ ] Repeat posts and recovery are specified before this is treated as finished.

## Depends on

BE-002. History, if required, is BE-009. The recovery rule is still open.

## Handoff evidence

`CampusDatabase.ResetAsync`, then `PlaceholderFloorData.ResetSemester`.
