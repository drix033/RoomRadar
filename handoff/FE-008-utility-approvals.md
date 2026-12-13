# FE-008: Utility account and room-use approvals

**Status:** Layout accepted for room-request cards and the faculty invite list. Account approval is not a screen. Room-use requests beyond this card stay Should and future.

**Where it lives:** `Utility/Dashboard` tabs `approvals` and `faculty`. Posts: `FinalizeRequest`, `InviteFaculty`.

## What the MVC app does now

- Requests lists cards already marked professor-approved, with Decline and Confirm & Release. Both confirm first.
- An empty queue says nothing is waiting. The tab shows the count.
- Instructors lists invited faculty as "Invite pending" and has an email form to send an invite.
- There is no screen for approving a professor account, and no Stale label.

## Still not done

- The FSD's utility approval of professor accounts.
- Who verifies utility accounts. That stays an open project question.
- Persistent invites.

## Acceptance still open

- [x] Professor-approved room requests can be confirmed or declined on this card.
- [ ] Professor account approval has a screen and a status.
- [ ] The utility-account verifier is named before that flow is drawn.

## Depends on

BE-008 and BE-002. Do not treat the request card as the account-approval feature.

## Handoff evidence

`Views/Utility/Dashboard.cshtml` approvals and faculty branches.
