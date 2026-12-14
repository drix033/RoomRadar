# BE-008: Utility account and room-use approvals

**Status:** Partial. Professor accounts stay inactive until a utility decision. A main utility admin or a representative approves a later utility account. Faculty invite links reload with the workflow snapshot.

**Where it lives:** `UtilityController.FinalizeRequest` and `InviteFaculty`.

## What the MVC app does now

- A utility session is required.
- Finalize confirms or declines a professor-approved request. Confirmation publishes the class when it does not clash.
- Invite faculty is stored in the workflow snapshot.
- A professor account stays inactive until a utility decision on the Accounts tab.
- The first utility account is active. Later utility accounts stay inactive until a named verifier exists. This brief does not name that person.

## Still not done

- Room-use requests stay out. The owner limited rooms to a lecture or a related class. A main utility admin or a representative approves a later utility account.

## Acceptance still open

- [x] Utility can confirm or decline a professor-approved request, and confirmation publishes the class.
- [x] Professor accounts stay inactive until a utility decision.
- [x] Later utility accounts stay inactive until a main utility admin or a representative approves them. The first utility account is active.

## Depends on

BE-002 and the open verifier question. The room-request card does not block or replace account approval.

## Handoff evidence

`AccountService` and `UtilityController.DecideAccount`. Users are rows in SQL Server.
