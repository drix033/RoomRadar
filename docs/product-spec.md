# RoomRadar product specification

**Status:** Draft derived from the supplied RoomRadar FSD v0.1. These requirements describe the proposal; they are not yet prioritized or approved for implementation. Confirm Must/Should/Could scope with the team before treating this as the delivery commitment.

## Product boundary

RoomRadar is proposed as a web application for room availability and schedule management in the South Wing, 5th floor, Main Building, PUP Santa Mesa. Students can browse room status without signing in. Professors, beadles, and utility personnel have role-specific schedule and approval workflows. Other wings/floors and native mobile apps are outside the proposal's first-release boundary.

## Functional requirements

### Public room browsing

- A student can view the room inventory and each room's current status without signing in.
- A room in use can show its professor, year/section, subject, and scheduled time range.
- The displayed status is derived from the schedule and current time, except when a maintenance state applies.

### Sign-in and roles

- Professors and utility personnel sign in using a code sent to their registered PUP email.
- The proposal describes a short-lived code, limited attempts, and a 12-hour signed-in session.
- The application enforces permissions by role for professors, beadles, and utility personnel.

### Schedule and approval workflows

- A schedule change cannot create an overlapping schedule for the same room.
- Professors manage their own class schedules and assign or remove beadles for selected subjects.
- A beadle can propose one-time changes only for subjects assigned by that professor. The existing schedule remains in effect while pending; rejection leaves it unchanged, and the decision is recorded.
- Professors can approve or reject beadle-submitted changes.
- Utility personnel can manage room schedules, review schedule-change history, and approve professor accounts and room-use requests.
- Utility personnel can mark rooms Broken or Unusable and clear schedules at semester start.

## Acceptance criteria to confirm

- The authoritative room inventory and initial professor, subject, year/section, and schedule data source are identified.
- The team defines the timezone, schedule boundaries, and class-time granularity used for status and overlap checks.
- The team decides precedence between maintenance states and scheduled In Use/Available status.
- Authentication code lifetime, attempt limit, delivery provider, and 12-hour session behavior are specified.
- Each role's permissions, approval transitions, audit-history fields, and semester-clear behavior are agreed.
- Must/Should/Could priorities and the delivery deadline are agreed before tasks become committed work.

## Not specified by this draft

The proposal does not settle the technical stack, API shape, database, hosting, screen design, error wording, or the open acceptance details above. See the [project brief](project-brief.md) for the current questions and decisions.
