# FE-001: Public room browser

**Status:** Layout accepted and reading SQL Server. A failed read shows a retry page. The lecture labs and their drawn order are confirmed.

**Where it lives:** `Student/Index`, rendered by `Views/Shared/_StudentFloorMap.cshtml`. `Home/Index` is not this map.

## What the MVC app does now

- Anyone can open the floor map with no sign-in.
- Filters are All, Available, In use, and Maintenance, each with a count. A filter dims the other rooms.
- Weekday chips are Mon–Sat. The selected day changes the classes shown.
- The drawn rooms are S511, S510, and S508 on the north, S501–S503 on the south, and S504 on the east. S505 and S506 stay in the database and are not drawn.
- Selecting a room fills the inspector with status, faculty, section, subject, and time. Broken and Unusable replace the class details.
- Wide screens use the blueprint. Narrow screens use the corridor plus a detail card.
- The page is server-rendered. There is no skeleton. Today's map can refresh status in place. The header clock uses Asia/Manila.

## Still not done

- The lecture labs are S511, S510, S508, and S501 through S504. S505, S506, and the faculty areas are not labs.
- Empty coverage is the "no class this day" note. A failed database read uses `Views/Student/Unavailable.cshtml`.

## Acceptance still open

- [x] Public browsing works without authentication.
- [x] Status labels are Available, In use, Broken, and Unusable, and Broken/Unusable win.
- [x] The schedule window shown around this map is 7:30 AM–9:00 PM.
- [x] A failed database read shows a retry page and does not show the error detail.
- [x] The lecture labs and their drawn order are confirmed. A room shows its code, name, seats, and status. A selected class shows the professor, subject, course code, section, and time.

## Depends on

BE-001. This screen does not book rooms.

## Handoff evidence

Route `Student/Index` calls `RoomAvailabilityService.GetFloorMapAsync`. Display codes drop the stored wing prefix, so SW5-501 is shown as S501. Layout matches the design brief. This brief is not a verification record.
