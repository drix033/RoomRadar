# FE-002: Role-based schedule workflows

**Status:** Proposed; pending Must/Should/Could prioritization and API/design agreement. Derived from RoomRadar FSD v0.1.

## Outcome

Give professors, beadles, and utility personnel interfaces for the schedule and approval actions permitted to each role.

## Scope

- Professor schedule management and assignment/removal of beadles for selected subjects.
- Beadle one-time change proposals for assigned subjects, with pending and resolved states.
- Professor review of beadle proposals; rejection preserves the existing schedule.
- Utility schedule administration, Broken/Unusable controls, account and room-use request review, change history, and semester-start schedule clearing, limited to the features the team prioritizes.
- Show permission-denied, validation, overlap-conflict, pending, rejection, and success states represented by the agreed API.

## Acceptance criteria to confirm

- The team confirms which workflows are in first-release scope and the exact permissions per role.
- UI behavior follows the approved screen flows and agreed API transitions.
- Pending or rejected changes are not presented as active schedules; rejected proposals do not replace the existing schedule.
- Destructive or broad actions such as semester clearing follow an agreed confirmation and recovery policy.

## Dependencies

- BE-002 and settled `docs/api-contract.md`.
- Harvey's approved role-specific flows and states.
- Confirmed Must/Should/Could priorities.

## Handoff evidence

Record the completed role paths and permission/failure-state evidence in the implementation plan. This brief does not select frontend libraries or routes.
