# BE-003: Professor schedule management

**Status:** Partial. Confirmed writes for the selected weekday use the SQL Server schedule table. A professor can change only a class whose instructor name matches the signed-in account. The timetable still shows every class for that day.

**Where it lives:** `InstructorController` posts `AddSchedule`, `EditSchedule`, and `RemoveSchedule`.

## What the MVC app does now

- A professor session is required.
- Adds and edits check the 7:30 AM–9:00 PM window and the hourly slots.
- The same room cannot take a range that starts before another range ends and ends after that range starts. A range that only touches the next range at one minute is allowed. That touching rule is confirmed.
- A Broken or Unusable room cannot be booked.
- The professor can change a published class only when the instructor name matches, and only on the weekday stored for that class.
- A confirmed add, edit, or remove is written to the SQL Server schedule table.

## Still not done

- Nothing further on the weekday. The add form sends the selected day, and the overlap check uses that day.

## Acceptance still open

- [x] Window and overlap checks exist for instructor posts.
- [x] Confirmed writes survive a restart and use the same schedule table as the public map.
- [x] One professor cannot change a class assigned to a different instructor name.

## Depends on

BE-002 for a real session. Does not depend on BE-004.

## Handoff evidence

`CampusDatabase.FindClashAsync` and `ScheduleOverlap`. No separate HTTP API.
