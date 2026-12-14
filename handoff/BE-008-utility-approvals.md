# BE-008: Utility account and room-use approvals

**Status:** Partial. Professor accounts stay inactive until a utility decision. Later utility accounts wait as well. The named verifier is still open. Faculty invite links reload with the workflow snapshot.

**Where it lives:** `UtilityController.FinalizeRequest` and `InviteFaculty`.

## What the MVC app does now

- A utility session is required.
- Finalize approves or declines a request that the in-memory flow already treats as professor-approved.
- Invite faculty stores the email on the in-memory invite list.
- No professor account is activated or blocked by these posts.
- No utility account is verified by a system administrator.

## Still not done

- Professor account states and the decision that activates them.
- The actor who verifies utility accounts. This brief does not choose that person.
- A persistent room-use sequence beyond the current in-memory request.

## Acceptance still open

- [x] Utility can confirm or decline a professor-approved request, and confirmation publishes the class.
- [x] Professor accounts stay inactive until a utility decision.
- [ ] Utility accounts stay inactive until the named verifier decides. The first utility account is active only so this screen can be used.

## Depends on

BE-002 and the open verifier question. The room-request card does not block or replace account approval.

## Handoff evidence

`PlaceholderFloorData` final-approval list and faculty invites. No account table.
