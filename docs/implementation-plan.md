# RoomRadar implementation tracker

**Status:** Layout review on 2026-12-13 accepted the current Razor screens as the visual baseline. The handoff briefs were rewritten the same day to the MVC app. The next work is the behavior those briefs still mark open, not another layout pass. Priorities follow the FSD and owner-approved Must-first direction. `Must` tasks define the first release; `Should` and `Could` tasks are retained for future updates. The maintenance alert is the Broken or Unusable tile and inspector note. No other channel was added.

**Design review (2026-12-13):** The public floor map, sign-in card, and instructor, beadle, and utility workspaces match the supplied layout set. Light and Dark stay in the menu. Night stays omitted. The invitation page is the current two-step form.

**Status note (2026-12-18):** Account creation is invitation-only. The seeded `r.bautista@pup.edu.ph` account is the System Administrator and invites utility personnel. A utility account invites professors. A professor invites a beadle for one class. Invitations last 7 days. There is no account-approval queue. Utility personnel confirm instructor-approved room requests. The instructor and utility schedule boards follow the selected weekday. A professor sees every class that day, with their own classes highlighted. A new booking is stored on that day. The beadle timetable still reads Friday. The earlier tracker behaviors remain: SQL Server, the workflow snapshot, personal-email sign-in, a 10-minute code, a 6-hour session, forgot password, the seven lecture labs, hourly times, and the Option 2 calendar. Room-use requests, schedule-change emails, permanent beadle replacement outside handover, and undoing a semester reset stay out. Deployment is still open.

**Integration note (2026-12-14):** The public floor map reads SQL Server through `RoomAvailabilityService`. Staff requests, beadle assignments, and maintenance flags reload from a workflow snapshot. The instructor and utility boards show the SQL Server classes for the selected weekday, plus pending requests. The beadle board still reads Friday. A newly added schedule, a utility-confirmed request, and later edits or removals of those rows update the SQL schedule the map reads. Unpublished sample classes stay off that board.

## Working sequence

1. The stack is ASP.NET Core MVC on .NET 11 with SQL Server Express. Do not reopen that choice for this release. [Technical options](technical-options.md) records the discussion that was not selected.
2. The public map and the staff workflows in the tracker are in the app. A task marked Partial still has a named leftover, such as the demo sign-in path or the workflow snapshot.
3. Deployment is still open. The mailbox password stays on the machine that sends mail.
4. Room-use requests, schedule-change emails, permanent beadle replacement outside handover, and undoing a semester reset stay out.

## Task tracker

| Task ID | Description | Priority | Owner | Status | Dependencies |
|---|---|---|---|---|---|
| FE-001 | Public room browser | Must (FR-008–012); maintenance alert addition | John Rafael | Lecture labs and drawn order are confirmed | — |
| BE-001 | Room availability read model | Must (FR-008–012); maintenance alert addition | Backend lead | Public read returns the seven lecture labs | — |
| FE-002 | Sign-in and session screens | Must (FR-001–004, 006–007); session is 6 hours | John Rafael | Sign-in session ends after 6 hours | — |
| BE-002 | Authentication and role authorization | Must (FR-001–004, 006–007); session is 6 hours | Backend lead | Hashed passwords, email codes, and a main utility approves later utility accounts | — |
| FE-003 | Professor schedule management | Must (FR-015–019); maintenance alert addition | John Rafael | Weekday board shows every class; own classes are highlighted and editable | — |
| BE-003 | Professor schedule API | Must (FR-015–019); maintenance alert addition | Backend lead | Confirmed writes for the selected weekday use the public schedule table | — |
| FE-004 | Beadle assignment screens | Must (FR-020–021, 025) | John Rafael | List, removal, and invitation reload | — |
| BE-004 | Beadle assignment permissions | Must (FR-020–021, 025) | Backend lead | A professor changes only their own subjects. Utility can remove any beadle. | — |
| FE-005 | Beadle change proposals | Must (FR-017–018, 021–024) | John Rafael | The request form offers only that beadle's assigned subjects | — |
| BE-005 | Beadle change proposal handling | Must (FR-017–024) | Backend lead | Every proposal is checked against the beadle's stored subjects | — |
| FE-006 | Professor proposal approvals | Must (FR-019, 022–024, 029) | John Rafael | Utility confirmation publishes; decline does not replace a published class | — |
| BE-006 | Approval decisions and schedule updates | Must (FR-018–019, 022–024, 029) | Backend lead | Decisions persist; no Stale state | — |
| FE-007 | Utility room administration | Must (FR-013–014); maintenance alert addition | John Rafael | Lock matches the public map; the selected weekday's classes can be edited | — |
| BE-007 | Utility room and maintenance operations | Must (FR-013–014); maintenance alert addition | Backend lead | Locks and history are stored | — |
| FE-008 | Utility account approvals (Must); room-use approvals left out | Must FR-007; FR-028 left out | John Rafael | Invitations replace the accounts queue. Utility personnel confirm instructor-approved room requests | — |
| BE-008 | Utility account approvals (Must); room-use requests left out | Must FR-007; FR-028 left out | Backend lead | Invited accounts are active on accept. There is no approval queue | — |
| FE-009 | Schedule change history view | Must (FR-029–030) | John Rafael | Professor history and utility audit list every stored row | — |
| BE-009 | Schedule change history | Must (FR-023, 029–030) | Backend lead | Changes and rejected attempts are stored, with no 50-line cap | — |
| FE-010 | Semester schedule clearing flow | Should (FR-032); FR-033 left out | John Rafael | Menu action clears the map so the new semester's schedules can be added | — |
| BE-010 | Semester schedule clearing operation | Should (FR-032); FR-033 left out | Backend lead | Clear deletes the public schedules. A second clear leaves the map empty | — |

Handoff details and acceptance notes live in the linked [`handoff/`](../handoff/) briefs. The [traceability matrix](requirements-traceability.md) maps every FSD ID and calls out partial coverage. Keep implementation status here; add a dated evidence link when work is verified.

## Dependency notes

- BE-003 and BE-004 are sequential by domain: the schedule/identity model informs assignments, so BE-004 depends on BE-003; BE-003 does not depend on assignments.
- Maintenance administration does not depend on account approval or room-use request workflows. History consumes events from schedule and utility workflows and does not gate them.
- FE-003 consumes the schedule contract and has no separate dependency on BE-004 unless the team explicitly adds assignment management to that screen.
- FE-001 and BE-001 are parallel contract collaborators; agree the public read shape before either declares integration complete.
- Any remaining task relationship should be updated here and in its brief together. Recheck the graph when scope changes.

## Readiness rule

Before implementation, confirm priority, owner, acceptance criteria, dependencies, and required product/API/design decisions. Mark a task ready only when its open requirements are resolved; never represent a proposal, mockup, or API stub as verified implementation.

**Layout accepted** means the screen is in the app and matches the 2026-12-13 layout set well enough to fill behavior. It does not mean the feature is verified. **Partial** means one real slice exists and the rest is still open. **Not started** means the persistent rules or the missing screen are still ahead.
