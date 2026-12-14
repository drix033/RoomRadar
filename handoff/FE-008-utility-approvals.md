# FE-008: Utility account and room-use approvals

**Status:** Layout accepted. The Accounts tab approves or declines a waiting user. A main utility admin or a representative approves a later utility account. Room-use requests beyond this card stay future.

**Where it lives:** `Utility/Dashboard` tabs `approvals` and `faculty`. Posts: `FinalizeRequest`, `InviteFaculty`.

## What the MVC app does now

- Requests lists cards already marked professor-approved, with Decline and Confirm & Release. Both confirm first.
- An empty queue says nothing is waiting. The tab shows the count.
- Instructors lists invited faculty as "Invite pending" and has an email form to send an invite.
- The Accounts tab lists waiting users and can approve or decline them. There is no Stale label.

## Still not done

- Room-use requests stay out. The owner limited rooms to a lecture or a related class. A main utility admin or a representative approves a later utility account from this tab.

## Acceptance still open

- [x] Professor-approved room requests can be confirmed or declined on this card.
- [x] Professor account approval has an Accounts tab. Waiting, approved, and declined are stored on the user.
- [x] A main utility admin or a representative approves a later utility account from the Accounts tab.

## Depends on

BE-008 and BE-002. Do not treat the request card as the account-approval feature.

## Handoff evidence

`Views/Utility/Dashboard.cshtml` approvals and faculty branches.
