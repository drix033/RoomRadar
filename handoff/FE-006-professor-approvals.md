# FE-006: Professor proposal approvals

**Status:** Layout accepted. Decisions are in memory.

**Where it lives:** `Instructor/Dashboard?tab=inbox`. Posts: `ApproveRequest`, `DeclineRequest`.

## What the MVC app does now

- The inbox lists room requests and beadle handovers. The tab shows the pending count.
- A room request shows Option 1 as primary and Option 2 as backup.
- Approve and Decline each open the confirm dialog.
- An empty inbox says there is nothing waiting.
- There is no Stale label. A card stays until Approve or Decline.
- Rejection does not add a reason field.

## Still not done

- The resulting schedule is not written to SQLite.
- The screen does not show a side-by-side "current schedule versus proposal" history after the decision. The card leaves the inbox.

## Acceptance still open

- [x] Pending cards, primary and backup labels, and confirm on Approve and Decline exist.
- [ ] After approval, the active schedule shown to students changes in the persistent store.
- [ ] After decline, the previous schedule remains the one on the public map.

## Depends on

BE-006.

## Handoff evidence

`Views/Instructor/Dashboard.cshtml` inbox branch. Design brief: no Stale label.
