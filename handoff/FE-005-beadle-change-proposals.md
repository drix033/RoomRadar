# FE-005: Beadle schedule change proposals

**Status:** Layout accepted. Requests reload from the workflow snapshot and stay visually pending until Approve or Decline. The form offers only subjects assigned to that beadle.

**Where it lives:** `Beadle/Dashboard` tabs `schedule`, `requests`, and `handover`. Posts: `SubmitRequest`, `RequestHandover`.

## What the MVC app does now

- Schedule & Request shows the section timetable beside a month calendar. Hovering a date fills Option 1.
- Option 1 and Option 2 each have the same calendar, room, start, and end. Option 2 starts on None. A day there is chosen by click, so moving across the calendar does not start a backup. Leaving Option 2 on None sends one room only.
- My Requests lists that beadle's requests. The tab count is the pending count.
- Handover keeps its tabs at the top left and centers the transfer card.
- A request stays on the card until it is approved or declined. There is no Stale label.
- A handover asks the professor to move one assigned subject to a classmate. Approval gives that classmate the role and removes it from the current beadle.
- The active timetable does not change just because a request is pending.

## Still not done

- Nothing further on the request form. The choices come from that beadle's stored assignments.

## Acceptance still open

- [x] The three tabs, calendar fill, and handover card exist.
- [x] The form only offers subjects assigned to that beadle.
- [x] Pending requests stay marked pending and reload after a restart, separate from published Friday classes.

## Depends on

BE-005 and BE-004.

## Handoff evidence

`Views/Beadle/Dashboard.cshtml` includes Withdraw. Pending requests reload from the workflow snapshot.
