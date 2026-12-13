# FE-007: Utility room administration

**Status:** Layout accepted. Room locks and the utility timetable are in memory.

**Where it lives:** `Utility/Dashboard` tabs `rooms` and `schedules`. Post: `SetRoomStatus`.

## What the MVC app does now

- Room Status shows the floor map with Facilities control on the right. Dark mode gives that panel a crimson border and tint.
- The panel shows the selected room, requires a reason, and offers Mark Broken, Mark Unusable, and, when a lock is on, Mark available.
- Broken and Unusable on the tile and in the inspector are the maintenance alert. This screen does not add email or a banner.
- Schedules is the 7:30 AM–9:00 PM timetable with All rooms, Available, In use, and Maintenance chips.
- An empty filter says no classrooms match.
- Release asks for confirmation.

## Still not done

- Locks are not stored on the SQLite room row, so the public map does not show a lock set from this panel.
- Which schedule fields utility personnel may edit is not settled. This tab is a view and filter, not a full editor.

## Acceptance still open

- [x] The facilities panel, reason field, and timetable filters exist.
- [x] The alert is the on-screen Broken or Unusable state.
- [ ] A lock set here is the status the public map reads.
- [ ] Unauthorized roles cannot post `SetRoomStatus`.

## Depends on

BE-007 and BE-002.

## Handoff evidence

`Views/Utility/Dashboard.cshtml`. The public map still uses `RoomAvailabilityService`, not this panel's store.
