# RoomRadar implementation plan

**Status:** Proposed task breakdown from the FSD v0.1. No item is implementation-ready until the product priorities and the linked open decisions are confirmed. Task identifiers are stable references for team discussion, not estimates or commitments.

## Proposed sequence

1. **Confirm requirements:** settle product priorities, room and schedule data ownership, timezone, schedule/status rules, roles, and the sign-in policy. Update the [product specification](product-spec.md).
2. **Agree the contract and design:** Harvey maps the student browsing flow and role-specific states; the backend lead and John Rafael agree on the room/schedule API, permissions, and errors. Record the settled API in `docs/api-contract.md` and approved design in `docs/design-brief.md`.
3. **Build the public read slice:** backend supplies room data and derived status; frontend renders the inventory and current schedule details.
4. **Build protected workflows:** implement sign-in, role permissions, schedule management, beadle proposals and approvals, utility administration, and history according to confirmed priority.
5. **Verify and rehearse:** record evidence for normal, overlap, pending/rejected, maintenance, and permission paths before making demo or readiness claims.

## Task briefs

| ID | Area | Proposed task | Brief |
|---|---|---|---|
| FE-001 | Frontend | Public room browser | [Brief](../handoff/FE-001-room-browser.md) |
| BE-001 | Backend | Room availability read model | [Brief](../handoff/BE-001-room-availability.md) |
| FE-002 | Frontend | Sign-in and session screens | [Brief](../handoff/FE-002-sign-in-and-session.md) |
| BE-002 | Backend | Authentication and role authorization | [Brief](../handoff/BE-002-authentication-and-roles.md) |
| FE-003 | Frontend | Professor schedule management | [Brief](../handoff/FE-003-professor-schedules.md) |
| BE-003 | Backend | Professor schedule API | [Brief](../handoff/BE-003-professor-schedules.md) |
| FE-004 | Frontend | Beadle assignment screens | [Brief](../handoff/FE-004-beadle-assignments.md) |
| BE-004 | Backend | Beadle assignment permissions | [Brief](../handoff/BE-004-beadle-assignments.md) |
| FE-005 | Frontend | Beadle change proposals | [Brief](../handoff/FE-005-beadle-change-proposals.md) |
| BE-005 | Backend | Beadle change proposal handling | [Brief](../handoff/BE-005-beadle-change-proposals.md) |
| FE-006 | Frontend | Professor proposal approvals | [Brief](../handoff/FE-006-professor-approvals.md) |
| BE-006 | Backend | Approval decisions and schedule updates | [Brief](../handoff/BE-006-professor-approvals.md) |
| FE-007 | Frontend | Utility room administration | [Brief](../handoff/FE-007-utility-room-administration.md) |
| BE-007 | Backend | Utility room and maintenance operations | [Brief](../handoff/BE-007-utility-room-administration.md) |
| FE-008 | Frontend | Utility account and room-use approvals | [Brief](../handoff/FE-008-utility-approvals.md) |
| BE-008 | Backend | Utility account and room-use approvals | [Brief](../handoff/BE-008-utility-approvals.md) |
| FE-009 | Frontend | Schedule change history view | [Brief](../handoff/FE-009-change-history.md) |
| BE-009 | Backend | Schedule change history | [Brief](../handoff/BE-009-change-history.md) |
| FE-010 | Frontend | Semester schedule clearing flow | [Brief](../handoff/FE-010-semester-reset.md) |
| BE-010 | Backend | Semester schedule clearing operation | [Brief](../handoff/BE-010-semester-reset.md) |

## Readiness rule

Before a task is assigned for implementation, confirm its priority, dependencies, acceptance criteria, and the API/design decisions it depends on. Keep status and verification evidence here; the task briefs explain scope and handoff expectations, not a second task tracker.
