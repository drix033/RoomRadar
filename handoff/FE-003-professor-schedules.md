# FE-003: Professor schedule management

**Status:** Layout accepted. The timetable follows the same weekday as the room-status map. It shows every class for that day. The signed-in professor's classes are highlighted, and other classes stay visible as background so rooms are not double-booked. Other professors' classes cannot be edited. Hourly slots and touching times are the confirmed rules.

**Where it lives:** `Instructor/Dashboard` tabs `status` and `schedules`. Posts: `AddSchedule`, `EditSchedule`, `RemoveSchedule`.

## What the MVC app does now

- Status reuses the floor map and marks the signed-in instructor's rooms with "Your class". The weekday chip changes the day on that map.
- Schedules shows the 7:30 AM–9:00 PM timetable. Selecting a block opens the inspector.
- The signed-in instructor can edit their own class on the selected weekday: room, start, and end. The time list is hourly. Other professors' classes are visible and cannot be edited.
- A second card books a room, section, and subject. Booking and edit ask for confirmation first.
- An empty selection says to pick a class. A rejected time or overlap stays on the card and uses the same form alert. There is no second conflict panel.
- The maintenance alert, when a room is Broken or Unusable, is that room's tile and inspector note.

## Still not done

- Nothing further on the weekday. A new booking uses the day selected on the timetable.

## Acceptance still open

- [x] The Status and Schedules screens, confirm step, and form alert exist.
- [x] Create, edit, and remove of that professor's own class persist in SQL Server for the selected weekday.
- [x] The increment is hourly, and a class that ends when the next one starts is not an overlap.

## Depends on

BE-003 and BE-002. Beadle assignment is FE-004.

## Handoff evidence

`InstructorController` writes the class for the selected weekday through `CampusDatabase`. `ScheduleOverlap` treats a shared endpoint as allowed. The design brief owns the alert presentation.
