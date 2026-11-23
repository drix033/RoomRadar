# RoomRadar design brief

**Status:** Working document. No visual references or UI/UX decisions have been supplied or approved yet. Harvey owns this document and should update it as the team reviews design material.

## Purpose

Keep the design references, approved visual direction, screen flows, and interaction states for RoomRadar in one place. The interface supports a web application for room availability and schedule management at the South Wing, 5th floor, Main Building, PUP Santa Mesa.

## Design references

Add references the team has actually reviewed. For each item, record its source and the specific idea worth considering; do not treat a reference as approval to copy its branding or assets.

| Reference | Source/link | Useful design idea | Decision/status |
|---|---|---|---|
| _Add reviewed reference_ | _URL or local path_ | _What it may inform_ | _To review / accepted / not using_ |

## Design direction to decide

- **Audience and context:** students checking room availability; professors, beadles, and utility personnel managing schedules and approvals.
- **Public information:** owner confirmed room and schedule details described in the FSD are public, including professor, year/section, subject, and time range.
- **Schedule display:** show times in `Asia/Manila`; allowed schedule window is 7:30 AM–9:00 PM. Exact increments and boundary behavior remain open.
- **Maintenance precedence:** Broken/Unusable overrides Available/In Use. Show a red alert to the affected scheduler and a reschedule path if the room remains unrepaired; timing, delivery channel, and repair transitions remain open.
- **Visual direction:** _To be proposed by Harvey and reviewed by the team._
- **Branding and assets:** _Confirm whether PUP/RoomRadar colors, marks, or other approved assets are available and permitted._
- **Responsive behavior:** _Define supported browser widths and any layout changes for smaller screens._
- **Accessibility:** use semantic structure, keyboard-operable controls, visible focus, readable contrast, and text labels in addition to color for room and approval states. Confirm the target standard with the team.

## Screen and flow inventory

Map screens to the feature briefs in the [implementation plan](implementation-plan.md). Add links to prototypes or images when they exist.

| Screen/flow | Primary user | Related feature | Design artifact | Status |
|---|---|---|---|---|
| Public room list and room details | Student | FE-001 | _Not supplied_ | To design |
| Sign-in and code verification | Professor / beadle / utility personnel | FE-002 | _Not supplied_ | To design |
| Professor schedule management | Professor | FE-003 | _Not supplied_ | To design |
| Beadle assignment and change proposal | Professor / beadle | FE-004, FE-005 | _Not supplied_ | To design |
| Proposal review | Professor | FE-006 | _Not supplied_ | To design |
| Room administration and maintenance status | Utility personnel | FE-007 | _Not supplied_ | To design |
| Account and room-use request review | Utility personnel | FE-008 | _Not supplied_ | To design; confirm room-use request priority |
| Schedule change history | Professor / utility personnel | FE-009 | _Not supplied_ | To design |
| Semester schedule clearing | Utility personnel | FE-010 | _Not supplied_ | To design; confirm recovery behavior |

## Shared interaction states

Design the relevant states for each screen, including:

- Loading, empty, and recoverable error.
- Form validation and successful completion.
- Permission denied or expired session.
- Schedule overlap conflict.
- Pending, approved, rejected, and stale proposal states.
- Available, In Use, Broken, and Unusable room states, with distinct text labels and agreed precedence.
- Confirmation and outcome for broad or consequential actions such as semester clearing.

## Handoff checklist

- [ ] Design references have a source link and review status.
- [ ] Main role-based flows and responsive behavior are documented.
- [ ] Loading, empty, error, validation, permission, conflict, and approval states are represented.
- [ ] Room and schedule states align with the agreed product rules and API contract.
- [ ] Approved design artifacts are linked and dated; unresolved choices stay marked as open.

## Decisions

Record approved choices here, with date, decision, and enough context to explain the choice. Until a choice is confirmed, label it as a proposal rather than settled direction.

| Date | Decision | Status | Context |
|---|---|---|---|
| — | No UI/UX decisions recorded yet. | Open | Awaiting team review and design references. |
