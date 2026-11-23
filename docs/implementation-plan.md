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
| FE-001 | Frontend | Public room browser | [handoff/FE-001-room-browser.md](../handoff/FE-001-room-browser.md) |
| BE-001 | Backend | Room availability read model | [handoff/BE-001-room-availability.md](../handoff/BE-001-room-availability.md) |
| FE-002 | Frontend | Role-based schedule workflows | [handoff/FE-002-schedule-workflows.md](../handoff/FE-002-schedule-workflows.md) |
| BE-002 | Backend | Schedule rules and approval workflow | [handoff/BE-002-schedule-workflows.md](../handoff/BE-002-schedule-workflows.md) |

## Readiness rule

Before a task is assigned for implementation, confirm its priority, dependencies, acceptance criteria, and the API/design decisions it depends on. Keep status and verification evidence here; the task briefs explain scope and handoff expectations, not a second task tracker.
