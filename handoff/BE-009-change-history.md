# BE-009: Schedule change history

**Status:** Partial. Changes are rows in `ChangeLogs`. A rejected schedule or request attempt is stored with area `rejected`. Retention is the latest 50 lines shown.

**Where it lives:** The audit strings on `PlaceholderFloorData`, shown by the utility audit tab.

## What the MVC app does now

- Some utility actions add a sentence to that list for the life of the process.
- The list can be filtered by rough keywords: request, room, schedule, and account or invite.
- It does not store actor, old value, and new value as fields.
- Rejected attempts are not a separate history record.
- Students and beadles have no read API for it.

## Still not done

- A persistent, attributable history row for schedule edits, approvals, rejections, and maintenance changes.
- Retention, filters, and who may query it, beyond the utility session list.

## Acceptance still open

- [x] A schedule or maintenance change writes actor, time, summary, old value, and new value.
- [x] A rejected schedule or request attempt is recorded.
- [x] Professor and utility reads are allowed. Student and beadle reads are refused because those roles have no history action.

## Depends on

BE-002, and the writes from BE-003, BE-006, BE-007, and BE-008. Those writes do not wait on this task.

## Handoff evidence

In-memory string list only. No history table.
