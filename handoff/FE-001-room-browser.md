# FE-001: Public room browser

**Status:** Layout accepted. The public map is the one Must screen that reads SQLite. Derived from RoomRadar FSD v0.1 and the 2026-12-13 design brief.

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

- The room inventory fields and how updates are supplied are still open in the project brief.
- Schedule increment size is still open. This screen does not book rooms.
- Empty and error coverage is the "no class this day" note. There is no separate failure page when the database read fails.

## Acceptance still open

- [x] Public browsing works without authentication.
- [x] Status labels are Available, In use, Broken, and Unusable, and Broken/Unusable win.
- [x] The schedule window shown around this map is 7:30 AM–9:00 PM.
- [ ] The team confirms the room list fields, sort order, and what a failed read shows.

## Depends on

BE-001. Staff writes are out of scope here and stay on `PlaceholderFloorData`.

## Handoff evidence

Route `Student/Index` calls `RoomAvailabilityService.GetFloorMapAsync`. Display codes drop the stored wing prefix, so SW5-501 is shown as S501. Layout matches the design brief. This brief is not a verification record.
