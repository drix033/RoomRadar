# RoomRadar project brief

## Known context

- Repository/project name: RoomRadar.
- The supplied Functional Specification Document (FSD), version 0.1, is a project proposal dated 2026-10-29. It describes a first-release web application for room availability and schedule management at the South Wing, 5th floor, Main Building, PUP Santa Mesa, Manila.
- Students can view room status and schedule details without signing in. Professors, beadles, and utility personnel have role-based schedule and approval permissions described in the proposal.
- The proposal calls for blocking overlapping schedules, reflecting room status from schedules and current time, and recording schedule-change history.
- Initial delivery is web-only and limited to the named wing and floor. Mobile applications and other building areas are out of scope in the proposal.
- The team has four role owners: you handle backend, Harvey handles UI/UX, John Rafael handles frontend, and Lowen handles pitching.
- No application source or technical stack is present in this checkout yet.

Treat the supplied proposal as the working functional scope. Confirm any ambiguity or change with the team and record the decision before changing downstream requirements.

## Product definition to establish

Capture concise answers here as they are confirmed:

- **Operational details:** Confirm the room inventory and the source/owner of professor, subject, year, section, and schedule data.
- **Time rules:** Confirm timezone, class-time granularity, schedule boundaries, and how status behaves when a room has both a schedule and a maintenance state.
- **Delivery details:** Confirm the target hosting environment, team deadline, and any school review or access requirements.

## Technical direction to establish

- Supported platform: web application for a modern browser, per the proposal. Deployment target is not yet confirmed.
- Language, framework, and data storage: not yet confirmed.
- External services and integrations: not yet confirmed.
- Development, build, and verification commands: not yet available in this checkout.

Choose technical direction after reviewing confirmed product needs and the repository's actual constraints. Document the settled architecture separately if it grows beyond this brief.

## Decision log

| Date | Decision | Status | Context |
|---|---|---|---|
| 2026-11-23 | Establish foundational repository guidance while keeping unknown product and stack details explicit. | Recorded | At the time, the checkout contained no application files; the supplied proposal now provides the functional scope baseline. |
| 2026-11-23 | Use the supplied RoomRadar FSD proposal v0.1 as the working functional scope reference and document team responsibilities. | Working baseline | Proposal supplied by the project owner; technical design and implementation are not yet present in this checkout. |

## Open questions

- What is the authoritative source for the initial room and class data, and who supplies it?
- How should maintenance status interact with the automatically derived Available/In Use status?
- Which proposal requirements are Must, Should, and Could for the team’s delivery timeline?
- Which stack, API shape, database, and deployment target fit the agreed delivery constraints?
