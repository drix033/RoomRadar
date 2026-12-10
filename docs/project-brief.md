# RoomRadar project brief

## Known context

- Repository/project name: RoomRadar.
- The supplied Functional Specification Document (FSD), version 0.1, is a project proposal dated 2026-10-29. It describes a first-release web application for room availability and schedule management at the South Wing, 5th floor, Main Building, PUP Santa Mesa, Manila.
- Students can view room status and schedule details without signing in. Professors, beadles, and utility personnel have role-based schedule and approval permissions described in the proposal.
- The proposal calls for blocking overlapping schedules, reflecting room status from schedules and current time, and recording schedule-change history.
- Initial delivery is web-only and limited to the named wing and floor. Mobile applications and other building areas are out of scope in the proposal.
- Utility staff and administrators supply and maintain room and class data.
- All room and schedule details described in the FSD are public, including room status, professor, year/section, subject, and time range.
- Schedules use Philippine time (`Asia/Manila`) and must fall within 7:30 AM–9:00 PM.
- Broken or Unusable overrides schedule-derived room status. The affected scheduler receives a red alert and a reschedule path if the room remains unrepaired; exact trigger timing and notification channel remain open.
- The team will implement FSD Must requirements first. Should and Could requirements remain recorded for future updates.
- The team has four role owners: you handle backend, Harvey handles UI/UX, John Rafael handles frontend, and Lowen handles pitching.
- The current implementation is an ASP.NET Core MVC application targeting .NET 11, with Razor views and C# view models. Authentication, invitations, schedules, requests, maintenance state, and audit entries use in-memory placeholder stores.
- Role dashboards are available for instructors, beadles, and utility staff. Role sessions and invitation acceptance remain placeholder flows and are not backed by persistent identity or storage.
- The public landing page is the six-room South Wing floor map (S501–S506); students do not need to sign in to view room status. Staff and beadles use the login flow.

Treat the supplied proposal as the working functional scope. Confirm any ambiguity or change with the team and record the decision before changing downstream requirements.

## Product definition to establish

Capture concise answers here as they are confirmed:

- **Operational details:** Utility staff and administrators own the initial room/class data. Confirm the actual inventory, required fields, and update procedure.
- **Time rules:** Philippine time and a 7:30 AM–9:00 PM schedule window are confirmed. Confirm allowed increments and boundary handling.
- **Maintenance alerts:** Broken/Unusable overrides schedule status; affected schedulers receive a red alert and reschedule path if repair is pending. Confirm alert timing/channel, what qualifies as unrepaired, and the reschedule state flow.
- **Account lifecycle:** Confirm who fulfils the FSD's project-team/system-administrator verification of utility accounts and how approved PUP accounts are provisioned.
- **Delivery details:** Confirm the target hosting environment, team deadline, and any school review or access requirements.

## Technical direction to establish

- Supported platform: web application for a modern browser, per the proposal. Deployment target is not yet confirmed.
- Language, framework, and data storage: not yet confirmed.
- External services and integrations: not yet confirmed.
- Development, build, and verification commands: not yet available in this checkout.

See [technical options](technical-options.md) for a proposal to discuss. No stack has been approved. Document the settled architecture after the team chooses it.

## Decision log

| Date | Decision | Status | Context |
|---|---|---|---|
| 2026-11-23 | Establish foundational repository guidance while keeping unknown product and stack details explicit. | Recorded | At the time, the checkout contained no application files; the supplied proposal now provides the functional scope baseline. |
| 2026-11-23 | Use the supplied RoomRadar FSD proposal v0.1 as the working functional scope reference and document team responsibilities. | Working baseline | Proposal supplied by the project owner; technical design and implementation are not yet present in this checkout. |
| 2026-11-23 | Preserve the original FSD unchanged in `docs/reference/` for shared team access. | Approved by project owner | Owner approved the PDF copy; its SHA-256 was checked against the supplied file. |
| 2026-11-23 | Utility staff and administrators supply and maintain room/class data. | Approved by project owner | The actual inventory and record fields still need to be provided. |
| 2026-11-23 | Use `Asia/Manila`; schedules must fit within 7:30 AM–9:00 PM. | Approved by project owner | Increment and endpoint handling remain to be specified. |
| 2026-11-23 | Make FSD room/schedule details public; Broken/Unusable overrides schedule status and triggers a red alert/reschedule path for the affected scheduler if unresolved. | Approved by project owner | Alert channel, trigger timing, and reschedule transitions remain open. |
| 2026-11-23 | Prioritize all FSD Must requirements first; retain Should and Could requirements for future updates. | Approved by project owner | See the requirements traceability matrix and task tracker. |
| 2026-12-10 | Use the six-room S501–S506 floor map as the public app landing page; reserve sign-in for staff and beadles. | Approved by project owner | Confirmed in the current implementation request; the prototype reference still contains older eight-room and student-login flows. |
| 2026-12-10 | Require a shared confirmation dialog for staff POST actions and a five-second countdown for semester reset. | Approved by project owner | Shared modal is connected to role-dashboard POST forms; reset uses the dangerous-action countdown. |
| 2026-12-10 | Add Instructor, Beadle, and Utility role dashboards plus a two-step invitation acceptance page. | Approved by project owner | Implemented as ASP.NET Core MVC controllers and Razor views backed by in-memory placeholder data. |

## Open questions

- What are the exact room inventory and class-record fields, and how are updates supplied?
- What schedule increments and boundary behavior apply within the approved daily window?
- When and how is a red maintenance alert delivered, and what status transitions define repaired versus still unusable?
- Who verifies utility-personnel accounts under the FSD's project-team/system-administrator requirement?
- Which stack, API shape, database, email delivery provider, and deployment target will the team approve?
