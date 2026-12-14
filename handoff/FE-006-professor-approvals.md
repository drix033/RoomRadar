# FE-006: Professor proposal approvals

**Status:** Layout accepted. Professor approval forwards the request to utility. Utility confirmation is what publishes the class. There is no Stale label.

**Where it lives:** `Instructor/Dashboard?tab=inbox`. Posts: `ApproveRequest`, `DeclineRequest`.

## What the MVC app does now

- The inbox lists room requests and beadle handovers. The tab shows the pending count.
- A room request shows Option 1 as primary and Option 2 as backup.
- Approve and Decline each open the confirm dialog.
- An empty inbox says there is nothing waiting.
- There is no Stale label. A card stays until Approve or Decline.
- Rejection does not add a reason field.

## Still not done

- Which professor may decide stays open until a subject is stored against one professor. The card itself forwards or declines as decided.

## Acceptance still open

- [x] Pending cards, primary and backup labels, and confirm on Approve and Decline exist.
- [x] Utility confirmation writes the class into the schedule table the public map reads.
- [x] Decline does not replace a published class. It removes only the linked pending slot.

## Depends on

BE-006.

## Handoff evidence

`Views/Instructor/Dashboard.cshtml` inbox branch. Design brief: no Stale label. Publishing happens in `UtilityController.FinalizeRequest`.
