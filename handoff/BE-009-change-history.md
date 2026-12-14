# BE-009: Schedule change history

**Status:** Partial. Changes are rows in `ChangeLogs`. A rejected schedule or request attempt is stored with area `rejected`. The list includes every stored row.

**Where it lives:** `CampusDatabase.RecordAsync` and `HistoryAsync`. The utility audit tab and the professor History tab read those rows.

## What the MVC app does now

- Schedule, maintenance, approval, and account changes write a `ChangeLogs` row with actor, time, summary, and old and new values when those values exist.
- A rejected schedule or request attempt is stored with area `rejected`.
- Professor history filters by the signed-in email. Utility reads the combined list.
- Students and beadles have no history action.

## Still not done

- Nothing further on retention. The read returns every stored row.

## Acceptance still open

- [x] A schedule or maintenance change writes actor, time, summary, old value, and new value.
- [x] A rejected schedule or request attempt is recorded.
- [x] Professor and utility reads are allowed. Student and beadle reads are refused because those roles have no history action.

## Depends on

BE-002, and the writes from BE-003, BE-006, BE-007, and BE-008. Those writes do not wait on this task.

## Handoff evidence

`ChangeLogs` in SQL Server. The in-memory audit list is still appended for the current utility session and shown with the SQL rows.
