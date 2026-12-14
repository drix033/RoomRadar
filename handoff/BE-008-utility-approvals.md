# BE-008: Utility account and room-use approvals

**Status:** Partial. Professor accounts stay inactive until a utility decision. Later utility accounts wait as well. The named verifier is still open. Faculty invite links reload with the workflow snapshot.

**Where it lives:** `UtilityController.FinalizeRequest` and `InviteFaculty`.

## What the MVC app does now

- A utility session is required.
- Finalize confirms or declines a professor-approved request. Confirmation publishes the class when it does not clash.
- Invite faculty is stored in the workflow snapshot.
- A professor account stays inactive until a utility decision on the Accounts tab.
- The first utility account is active. Later utility accounts stay inactive until a named verifier exists. This brief does not name that person.

## Still not done

- The actor who verifies later utility accounts. This brief does not choose that person.

## Acceptance still open

- [x] Utility can confirm or decline a professor-approved request, and confirmation publishes the class.
- [x] Professor accounts stay inactive until a utility decision.
- [ ] Utility accounts stay inactive until the named verifier decides. The first utility account is active only so this screen can be used.

## Depends on

BE-002 and the open verifier question. The room-request card does not block or replace account approval.

## Handoff evidence

`AccountService` and `UtilityController.DecideAccount`. Users are rows in SQL Server.
