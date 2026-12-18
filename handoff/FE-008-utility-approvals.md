# FE-008: Utility account and room-use approvals

**Status:** Layout accepted. The system administrator invites utility personnel from the Instructors tab. A utility account invites professors from that same tab. The Requests tab is for utility personnel and lists instructor-approved room requests. There is no account-approval queue. Room-use requests stay out.

**Where it lives:** `Utility/Dashboard` tabs `approvals` and `faculty`. Posts: `FinalizeRequest`, `InviteFaculty`.

## What the MVC app does now

- Requests lists cards already marked professor-approved, with Decline and Confirm & Release. Both confirm first.
- An empty queue says nothing is waiting. The tab shows the count.
- Instructors lists the invitations sent by the signed-in account, with status, expiry, resend, and revoke. The system administrator sees the utility invitation form. A utility account sees the professor invitation form.
- Requests is shown to utility personnel. It lists rooms a professor already approved. Utility can decline or confirm and release the room.

## Still not done

- Room-use requests stay out. The owner limited rooms to a lecture or a related class.

## Acceptance still open

- [x] Professor-approved room requests can be confirmed or declined on this card.
- [x] Account approval is not a screen. Invitations create the account.
- [x] The system administrator invites utility personnel. A utility account invites professors. Utility personnel confirm instructor-approved room requests.

## Depends on

BE-008 and BE-002. Do not treat the request card as the account-approval feature.

## Handoff evidence

`Views/Utility/Dashboard.cshtml` approvals and faculty branches.
