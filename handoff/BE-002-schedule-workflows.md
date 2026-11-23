# BE-002: Schedule rules and approval workflow

**Status:** Proposed; pending Must/Should/Could prioritization and API/data decisions. Derived from RoomRadar FSD v0.1.

## Outcome

Enforce schedule ownership, room-conflict rules, role permissions, beadle approvals, and the schedule-change history required by the agreed first-release scope.

## Scope

- Prevent overlapping schedules for the same room using agreed time and timezone rules.
- Enforce professor ownership of class schedules and beadle assignment boundaries.
- Keep a beadle's one-time schedule proposal pending until the professor approves or rejects it; preserve the existing schedule on rejection and record the decision.
- Support utility schedule administration, room maintenance states, professor account and room-use request approvals, history review, and semester clearing as prioritized by the team.
- Document role authorization, validation, conflict, and transition responses in the shared API contract.

## Acceptance criteria to confirm

- Role permissions, identity verification, schedule granularity, time boundaries, and conflict semantics are explicit.
- Concurrent changes cannot silently create an overlap.
- Every approved/rejected proposal and schedule change records the agreed actor, time, prior state, new state, and reason fields.
- Semester clearing behavior and any undo/recovery expectations are agreed before implementation.
- Automated verification cases are defined after the repository's stack and test commands are selected.

## Dependencies

- Confirmed product priorities and decisions in the [project brief](../docs/project-brief.md).
- Shared `docs/api-contract.md` agreed with frontend.
- BE-001 room and schedule data model.

## Handoff evidence

Record conflict, permission, approval, and history verification evidence in the implementation plan. No server framework, database, or endpoint naming is prescribed at this stage.
