# BE-008: Utility account and room-use approvals

**Status:** Not started for account approval. Room-request confirmation and faculty invite exist only in memory. Room-use requests as a separate Should workflow stay future.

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

- [x] Utility can confirm or decline an in-memory professor-approved request.
- [ ] Professor accounts stay inactive until a utility decision.
- [ ] Utility accounts stay inactive until the named verifier decides.

## Depends on

BE-002 and the open verifier question. The room-request card does not block or replace account approval.

## Handoff evidence

`PlaceholderFloorData` final-approval list and faculty invites. No account table.
