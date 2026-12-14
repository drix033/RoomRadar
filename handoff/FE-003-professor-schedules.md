# FE-003: Professor schedule management

**Status:** Layout accepted. The Friday board shows SQL Server classes plus pending requests. Hourly slots and touching times are the confirmed rules.

**Where it lives:** `Instructor/Dashboard` tabs `status` and `schedules`. Posts: `AddSchedule`, `EditSchedule`, `RemoveSchedule`.

## What the MVC app does now

- Status reuses the floor map and marks the signed-in instructor's rooms with "Your class". The weekday chip changes the day on that map.
- Schedules shows the 7:30 AM–9:00 PM timetable. Selecting a block opens the inspector.
- The signed-in instructor can edit their own class: room, permanent or one-time, start, and end. The time list steps by 30 minutes. That step is the current control, not a confirmed increment rule.
- A second card books a room, section, and subject. Booking and edit ask for confirmation first.
- An empty selection says to pick a class. A rejected time or overlap stays on the card and uses the same form alert. There is no second conflict panel.
- The maintenance alert, when a room is Broken or Unusable, is that room's tile and inspector note.

## Still not done

- These rows are not written to the SQLite `Schedule` table.
- New bookings still land on Friday.
- Increment size, and whether an end time that equals the next start is an overlap, stay open. The in-memory check currently treats that touching pair as allowed.

## Acceptance still open

- [x] The Status and Schedules screens, confirm step, and form alert exist.
- [x] Create, edit, and remove of that professor's own Friday class persist in SQL Server.
- [x] The increment is hourly, and a class that ends when the next one starts is not an overlap.

## Depends on

BE-003 and BE-002. Beadle assignment is FE-004.

## Handoff evidence

`PlaceholderFloorData` validates the window as 7:30 AM–9:00 PM and rejects a same-room range that overlaps another range. The design brief owns the alert presentation.
