# BE-010: Semester schedule clearing

**Status:** The clear deletes the SQL Server schedules the public map reads and releases room locks. The next semester's schedules are added afterward. There is no undo.

**Where it lives:** `UtilityController.ResetSemester`.

## What the MVC app does now

- A utility session is required.
- The post deletes the SQL Server schedules the public map reads and sets rooms back to usable, then clears in-memory schedules, requests, and locks.
- Faculty invites are not part of that clear.
- The clear is recorded in history.
- There is no undo and no separate rule for posting the clear twice. The action was not run on the live database.

## Still not done

- Nothing further. A repeated clear deletes whatever schedules are on the map at that time, then leaves it empty.

## Acceptance still open

- [x] A utility post clears staff schedules, requests, and room locks.
- [x] The clear also deletes the schedule rows the public map reads.
- [x] A repeated clear leaves the map empty. The old schedules are not restored.

## Depends on

BE-002. History, if required, is BE-009. The clear does not restore the old schedules.

## Handoff evidence

`CampusDatabase.ResetAsync`, then `PlaceholderFloorData.ResetSemester`.
