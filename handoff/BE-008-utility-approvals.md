# BE-008: Utility account and room-use approvals

**Status:** Partial. The system administrator invites utility personnel. A utility account invites professors by email. Utility personnel confirm instructor-approved room requests. There is no account-approval queue. Faculty invitations reload from the workflow snapshot.

**Where it lives:** `UtilityController.FinalizeRequest` and `InviteFaculty`.

## What the MVC app does now

- A utility session is required.
- Finalize confirms or declines a professor-approved request. Confirmation publishes the class when it does not clash.
- A utility account sends a professor invitation. The system administrator sends a utility invitation. The email contains the registration link. The raw token is not stored.
- New accounts are active when the invitation is accepted. There is no account-approval queue.

## Still not done

- Room-use requests stay out. The owner limited rooms to a lecture or a related class.

## Acceptance still open

- [x] Utility can confirm or decline a professor-approved request, and confirmation publishes the class.
- [x] A utility account can invite a professor, and cannot invite another utility account.
- [x] Only the seeded system administrator can invite a utility account.

## Depends on

BE-002. Utility personnel confirm instructor-approved room requests. Account creation stays on the invitation.

## Handoff evidence

`UtilityController.FinalizeRequest` and `InviteFaculty`. Users are rows in SQL Server.
