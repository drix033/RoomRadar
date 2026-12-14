# RoomRadar product specification

**Status:** Working product scope based on FSD v0.1 and project-owner clarifications. Implement FSD Must requirements first. Preserve Should and Could requirements for future updates. See the [traceability matrix](requirements-traceability.md) for source IDs, priorities, and coverage.

## Product boundary

RoomRadar is proposed as a web application for room availability and schedule management in the South Wing, 5th floor, Main Building, PUP Santa Mesa. Students can browse room status without signing in. Professors, beadles, and utility personnel have role-specific schedule and approval workflows. Other wings/floors and native mobile apps are outside the proposal's first-release boundary.

## Functional requirements

### Public room browsing

- A student can view the room inventory and each room's current status without signing in.
- Room and schedule details described in the FSD are public, including professor, year/section, subject, and scheduled time range.
- Schedules use `Asia/Manila` and must fit within 7:30 AM–9:00 PM.
- The displayed status is derived from the schedule and current time; Broken or Unusable overrides schedule-derived status.
- If a scheduled room is marked Broken or Unusable, the affected scheduler is notified with a red alert and given a reschedule path if it remains unrepaired. Alert channel, timing, and exact state transitions remain to be specified.

### Sign-in and roles

- Professors, beadles, and utility personnel sign in with email and password, then verify a code sent to their registered PUP email.
- The FSD specifies a 5-to-10-minute code lifetime and at most three failed entries per code without account lockout. The exact code lifetime and delivery provider remain to be selected.
- Twelve-hour session expiry is Should priority and is deferred from the Must-first release unless the team later reprioritizes it.
- Professor accounts require utility approval. A later utility account stays inactive until a main utility admin or a representative approves it. The first utility account is active.
- Passwords must never be stored in plain text.
- The application enforces permissions by role for professors, beadles, and utility personnel.

### Schedule and approval workflows

- A schedule change cannot create an overlapping schedule for the same room.
- Professors manage their own class schedules and assign or remove beadles for selected subjects.
- A beadle can propose one-time changes only for subjects assigned by that professor. The existing schedule remains in effect while pending; rejection leaves it unchanged, and the decision is recorded.
- Professors can approve or reject beadle-submitted changes.
- Utility personnel can create, edit, and delete schedules for all rooms, set/clear Broken or Unusable, approve professor accounts, and review schedule history.
- Professors may change their own fixed weekly schedules; professors, utility personnel, and beadles may make permitted one-time changes. All same-room overlaps are blocked.
- Pending beadle proposals are visible only to beadles, professors, and utility personnel. Every proposal requires professor approval; rejection preserves the active schedule and records the attempt.
- Professors and utility personnel can remove beadle access. Beadle permission transfer is Should; permanent beadle changes with approval are Could.
- Utility personnel can clear schedules at semester start (Should); undo/redo is also Should and remains future scope.
- Room-use requests stay out of this release. Labs are scheduled for a lecture or a related class. A beadle handover transfers that subject to a classmate when the professor approves it.
- Schedule-change history records the actor, old/new values, and time, including rejected attempts; only professors and utility personnel can view it.
- Email notices to users affected by schedule changes are Should and remain future scope.

## Remaining acceptance criteria to confirm

- Utility staff/admins provide the initial room and class data; the inventory, required fields, and update process still need to be supplied.
- Confirm schedule increments and whether start/end boundaries are inclusive within the approved daily window.
- Define alert channel/timing, repair state, and the reschedule transition when a room remains Broken or Unusable.
- Choose an exact OTP lifetime from the FSD's 5–10-minute range and select its delivery provider.
- Define who performs project-team/system-administrator verification of utility accounts.
- Detail overlap responses and approval/history edge cases in the API contract.
- Agree on technical stack, email provider, and deployment approach.

## Not specified by this draft

The FSD does not settle the technical stack, API shape, database, hosting, screen design, or error wording. See the [project brief](project-brief.md) for current questions and [technical options](technical-options.md) for a nonbinding recommendation.
