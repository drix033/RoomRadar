# FE-009: Schedule change history

**Status:** Partial. The utility audit list is the only history surface. Professors do not have this view.

**Where it lives:** `Utility/Dashboard?tab=audit`.

## What the MVC app does now

- One list for the current session, with chips All, Requests, Room status, Schedule, and Accounts.
- An empty filter says nothing was recorded.
- The list is read-only text. It is not the professor history screen from the FSD.
- Students and beadles do not get this tab. A professor who opens the utility workspace is sent to the login card.

## Still not done

- Actor, old value, and new value as separate fields.
- A professor history page.
- Entries that survive a restart.

## Acceptance still open

- [x] Utility has a session log with those filters.
- [ ] Professors can read history for their own changes.
- [ ] Students and beadles cannot read it once the real history exists.
- [ ] The list shows actor, time, room or schedule, and before/after values.

## Depends on

BE-009. The design brief does not add another history layout yet.

## Handoff evidence

Audit branch of `Views/Utility/Dashboard.cshtml`.
