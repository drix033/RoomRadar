# BE-001: Room availability read model

**Status:** Partial. The public read exists. Staff workflows do not use it yet. The app is ASP.NET Core MVC with SQLite and Entity Framework.

**Where it lives:** `Services/RoomAvailabilityService.cs`, used by `StudentController.Index`. Rooms and section schedules come from the SQLite database seeded in `Data/SeedData.cs`.

## What the MVC app does now

- Returns the rooms and schedules the public map draws, without sign-in.
- Status uses the current Asia/Manila clock when the selected weekday is today. A class start counts as in use. The end does not.
- On any other weekday, a room with a later class still reads Available and the map shows that class as next.
- Broken and Unusable override the schedule.
- Public fields on a selected room include faculty, section, subject, and time range.
- The allowed window for a schedule is 7:30 AM–9:00 PM.

## Still not done

- Instructor, beadle, and utility maps and writes still use `PlaceholderFloorData`, not these tables.
- Exact inventory fields and the update source are still open.
- Schedule increment size is still open.
- Whether a class that ends at the same minute the next one starts is an overlap is still open. This read model does not write schedules.

## Acceptance still open

- [x] The public floor map has a server-side read model on SQLite.
- [x] Broken and Unusable take precedence over Available and In Use.
- [ ] Staff reads and writes share this model.
- [ ] Inventory fields, increment size, and a failed-read response are confirmed.

## Depends on

FE-001 consumes this read. Product decisions in the project brief still gate the remaining acceptance items.

## Handoff evidence

`RoomAvailabilityService.GetFloorMapAsync` is the public path. No separate JSON API was added. The MVC action is the contract for this slice.
