# FE-009: Schedule change history

**Status:** Partial. Professors have a History tab for their own rows. Utility Audit Logs read the same table. Each line includes the actor, time, and the before/after values when they were stored.

**Where it lives:** `Utility/Dashboard?tab=audit`.

## What the MVC app does now

- Utility audit is one list, with chips All, Requests, Room status, Schedule, and Accounts.
- An empty filter says nothing was recorded.
- Professors have a History tab limited to their own rows.
- Students and beadles do not get this tab. The wrong role is sent to the login card.

## Still not done

- Nothing further on the list length. Every stored history row is shown, newest first.

## Acceptance still open

- [x] Utility has an audit list with those filters, backed by the history table.
- [x] Professors can read history for their own changes.
- [x] Students and beadles have no history page. Opening a staff page without that role returns to login.
- [x] The list shows actor, time, the action, and before/after values when the change stored them.

## Depends on

BE-009. The design brief does not add another history layout yet.

## Handoff evidence

Utility audit in `Views/Utility/Dashboard.cshtml` and the instructor History tab. Both read `ChangeLogs`.
