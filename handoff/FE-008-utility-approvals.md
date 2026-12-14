# FE-008: Utility account and room-use approvals

**Status:** Layout accepted. The Accounts tab approves or declines a waiting user. The named verifier for later utility accounts is still open. Room-use requests beyond this card stay future.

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
- [x] Professor account approval has an Accounts tab. Waiting, approved, and declined are stored on the user.
- [ ] The utility-account verifier is named before that flow is treated as finished.

## Depends on

BE-008 and BE-002. Do not treat the request card as the account-approval feature.

## Handoff evidence

`Views/Utility/Dashboard.cshtml` approvals and faculty branches.
