# BE-001: Room availability read model

**Status:** Partial. The public map and the instructor and utility boards read SQL Server for the selected weekday. The beadle timetable still reads Friday. Confirmed schedule writes and maintenance locks update those same rows. Pending requests still live in the workflow snapshot.

**Where it lives:** `Services/RoomAvailabilityService.cs`, used by `StudentController.Index`. Rooms and section schedules come from SQL Server.

## What the MVC app does now

- Returns the rooms and schedules the public map draws, without sign-in.
- Status uses the current Asia/Manila clock when the selected weekday is today. A class start counts as in use. The end does not.
- On any other weekday, a room with a later class still reads Available and the map shows that class as next.
- Broken and Unusable override the schedule.
- Public fields on a selected room include faculty, section, subject, and time range.
- The allowed window for a schedule is 7:30 AM–9:00 PM.

## Still not done

- The read model returns the seven lecture labs in drawn order. S505 and S506 stay in the database as faculty rooms and are not returned as labs.

## Acceptance still open

- [x] The public floor map has a server-side read model on SQL Server.
- [x] Broken and Unusable take precedence over Available and In Use.
- [x] Staff weekday reads and confirmed writes share this model. Maintenance locks update the same rooms.
- [x] A failed database read returns the retry page.
- [x] Inventory fields are confirmed. Hourly slots and touching times are already decided.

## Depends on

FE-001 consumes this read. Product decisions in the project brief still gate the remaining acceptance items.

## Handoff evidence

`RoomAvailabilityService.GetFloorMapAsync` is the public path. No separate JSON API was added. The MVC action is the contract for this slice.
