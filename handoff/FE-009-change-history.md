# FE-009: Schedule change history

**Status:** Partial. Professors have a History tab for their own rows. Utility Audit Logs read the same table. Each line includes the actor, time, and the before/after values when they were stored.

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

- [x] Utility has an audit list with those filters, backed by the history table.
- [x] Professors can read history for their own changes.
- [x] Students and beadles have no history page. Opening a staff page without that role returns to login.
- [x] The list shows actor, time, the action, and before/after values when the change stored them.

## Depends on

BE-009. The design brief does not add another history layout yet.

## Handoff evidence

Audit branch of `Views/Utility/Dashboard.cshtml`.
