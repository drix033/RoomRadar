# BE-009: Schedule change history

**Status:** Not started as a history store. Utility actions append lines to an in-memory list.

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

- [ ] Each material schedule and maintenance change writes actor, time, target, old value, and new value.
- [ ] A rejected attempt is recorded.
- [ ] Professor and utility reads are allowed. Student and beadle reads are refused.

## Depends on

BE-002, and the writes from BE-003, BE-006, BE-007, and BE-008. Those writes do not wait on this task.

## Handoff evidence

In-memory string list only. No history table.
