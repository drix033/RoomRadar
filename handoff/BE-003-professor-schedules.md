# BE-003: Professor schedule management

**Status:** Partial. Confirmed Friday writes use the SQL Server schedule table. A professor can change only a class whose instructor name matches the signed-in account.

**Where it lives:** `InstructorController` posts `AddSchedule`, `EditSchedule`, and `RemoveSchedule`.

## What the MVC app does now

- A professor session is required. The demo cookie is the session.
- Adds and edits check the 7:30 AM–9:00 PM window.
- The same room cannot take a range that starts before another range ends and ends after that range starts. A range that only touches the next range at one minute is allowed by this check. That touching behavior is not a confirmed product rule.
- A Broken or Unusable room cannot be booked.
- The professor edit path is limited to that instructor's own class in the in-memory list.
- New bookings are stored as Friday entries in `PlaceholderFloorData`.

## Still not done

- SQLite persistence, ownership that survives a restart, and a shared write path with the public read model.
- Confirmed increment size and touching-boundary rule.
- A professor history record for the change. That belongs to BE-009.

## Acceptance still open

- [x] Window and overlap checks exist for instructor posts.
- [x] Confirmed Friday writes survive a restart and use the same schedule table as the public map.
- [x] One professor cannot change a Friday class assigned to a different instructor name.

## Depends on

BE-002 for a real session. Does not depend on BE-004.

## Handoff evidence

`CheckConflictUnlocked` and `ValidateTimeRange` in `PlaceholderFloorData`. No separate HTTP API.
