# FE-005: Beadle schedule change proposals

**Status:** Layout accepted. Requests reload from the workflow snapshot and stay visually pending until Approve or Decline. The form is still fixed to the demo section.

**Where it lives:** `Beadle/Dashboard` tabs `schedule`, `requests`, and `handover`. Posts: `SubmitRequest`, `RequestHandover`.

## What the MVC app does now

- Schedule & Request shows the section timetable beside a month calendar. Hovering a date fills the request date.
- The request form posts a primary option and a backup option.
- My Requests lists that beadle's requests. The tab count is the pending count.
- Handover keeps its tabs at the top left and centers the transfer card.
- A request stays on the card until it is approved or declined. There is no Stale label.
- The active timetable does not change just because a request is pending.

## Still not done

- The beadle cannot withdraw a request from this screen.
- Requests are not limited to a persistent subject assignment.
- Nothing is stored past the current process.

## Acceptance still open

- [x] The three tabs, calendar fill, and handover card exist.
- [ ] The form only offers subjects assigned to that beadle. It is still fixed to BSIT31D.
- [x] Pending requests stay marked pending and reload after a restart, separate from published Friday classes.

## Depends on

BE-005 and BE-004.

## Handoff evidence

`Views/Beadle/Dashboard.cshtml`. Posts go to `PlaceholderFloorData`.
