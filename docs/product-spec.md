# RoomRadar product specification

**Status:** Working product scope based on FSD v0.1 and the decisions in the [project brief](project-brief.md). The behaviors below are what the MVC app does, except where a line says the item is left out. See the [traceability matrix](requirements-traceability.md) for each FR ID.

## Product boundary

RoomRadar is the web application for room availability and schedule management in the South Wing, 5th floor, Main Building, PUP Santa Mesa. Students browse room status without signing in. Professors, beadles, and utility personnel have role-specific schedule and approval workflows. Other wings, floors, and native mobile apps are outside this release.

## Functional requirements

### Public room browsing

- A student can view the room inventory and each room's current status without signing in.
- Room and schedule details described in the FSD are public, including professor, year/section, subject, and scheduled time range.
- Schedules use `Asia/Manila` and must fit within 7:30 AM–9:00 PM.
- The displayed status is derived from the schedule and current time; Broken or Unusable overrides schedule-derived status.
- If a scheduled room is marked Broken or Unusable, the tile and the inspector show that state. Repaired returns the room to usable. No email or banner is sent.

### Sign-in and roles

- Professors, beadles, and utility personnel sign in with a personal email and password, then a 6-digit code. Real accounts receive the code by email. Demo accounts show `482901` on the page. Forgot password uses a separate code and then saves a password of at least 8 characters.
- The code lasts 10 minutes and allows 3 wrong entries. After the third wrong entry the code is dead and a new one can be requested. The account is not locked.
- A signed-in session lasts 6 hours. The FSD's 12-hour session was not used.
- There is no public registration. The seeded `r.bautista@pup.edu.ph` account is the System Administrator and invites utility personnel. A utility account invites professors. A professor invites a beadle for one class. The invitation lasts 7 days, the email is locked, and the role comes from the invitation. There is no account-approval queue. Utility personnel confirm instructor-approved room requests.
- Passwords must never be stored in plain text.
- The application enforces permissions by role for professors, beadles, and utility personnel.

### Schedule and approval workflows

- A schedule change cannot create an overlapping schedule for the same room. Times step by the hour from 7:30 AM through 9:00 PM. Touching endpoints are allowed. The lecture labs are S511, S510, S508, and S501 through S504. A course code fills the subject name. COMP-018 is Web Development.
- The professor timetable follows the selected weekday and shows every class that day. That professor's classes are highlighted. Only those classes can be edited or removed. A new booking uses the selected day. Professors assign or remove beadles for their own sections and subjects.
- A beadle can propose one-time changes only for subjects assigned by that professor. The existing schedule remains in effect while pending; rejection leaves it unchanged, and the decision is recorded.
- Professors can approve or reject beadle-submitted changes.
- Utility personnel can create, edit, and delete schedules for all rooms on the selected weekday, set or clear Broken or Unusable, invite professors by email, confirm instructor-approved room requests, and review schedule history. The system administrator uses that workspace except the Requests tab, and is the only account that can invite utility personnel.
- Professors may change their own fixed weekly schedules; professors, utility personnel, and beadles may make permitted one-time changes. All same-room overlaps are blocked.
- Pending beadle proposals are visible only to beadles, professors, and utility personnel. Every proposal requires professor approval; rejection preserves the active schedule and records the attempt.
- Professors and utility personnel can remove beadle access. Beadle permission transfer is Should; permanent beadle changes with approval are Could.
- Utility personnel can clear schedules at semester start. The clear deletes the public schedules and does not restore them. Undo and redo stay out of this release.
- Room-use requests stay out of this release. Labs are scheduled for a lecture or a related class. A beadle handover transfers that subject to a classmate when the professor approves it.
- Schedule-change history records the actor, old/new values, and time, including rejected attempts; only professors and utility personnel can view it.
- Email notices to users affected by schedule changes are Should and remain future scope.

## Still open

- The deployment target is not chosen.
- The mailbox password is set on the machine that sends mail. It is not stored in the repository.

## Not part of this release

Room-use requests, permanent beadle replacement outside handover, schedule-change emails, and undoing a semester reset. The app does not expose a separate JSON API. Staff actions are MVC posts.
