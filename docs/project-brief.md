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
- The current implementation is an ASP.NET Core MVC application targeting .NET 11, with Razor views, C# view models, and Entity Framework Core. Rooms, confirmed schedules, accounts, login codes, email notes, and change history are stored in SQL Server Express (`localhost\SQLEXPRESS`, database `RoomRadar`). Pending requests, beadle assignments, and invitations reload from a workflow snapshot.
- Professors, beadles, and utility staff sign in with a personal email and password, then a 6-digit code. A session lasts 6 hours. Demo accounts show the code on the page. Real accounts receive it by email. Forgot password uses a separate code. There is no public registration. The seeded `r.bautista@pup.edu.ph` account is the System Administrator and invites utility personnel. The sign-in card also keeps a seeded utility demo, `l.santos@pup.edu.ph`, so that role can be opened without waiting for an invitation email. Utility personnel invite professors by email and confirm instructor-approved room requests. The system administrator does not see that Requests tab. A professor sees every class for the selected weekday, with their own classes highlighted, and invites a beadle for one of their own classes. A new booking uses that selected day. Invitations expire after 7 days, can be revoked or resent, and the raw token is not stored. There is no account-approval queue.
- The public landing page is the South Wing floor map for S511, S510, S508, and S501–S504. Students do not need to sign in. S505, S506, and the faculty areas are not lecture labs.

Treat the supplied proposal as the working functional scope. Confirm any ambiguity or change with the team and record the decision before changing downstream requirements.

## Product definition to establish

Capture concise answers here as they are confirmed:

- **Operational details:** Utility staff and administrators own the initial room/class data. Confirm the actual inventory, required fields, and update procedure.
- **Time rules:** Philippine time and a 7:30 AM–9:00 PM schedule window are confirmed. Confirm allowed increments and boundary handling.
- **Maintenance alerts:** Broken/Unusable overrides schedule status; affected schedulers receive a red alert and reschedule path if repair is pending. Confirm alert timing/channel, what qualifies as unrepaired, and the reschedule state flow.
- **Account lifecycle:** Confirm who fulfils the FSD's project-team/system-administrator verification of utility accounts and how approved PUP accounts are provisioned.
- **Delivery details:** Confirm the target hosting environment, team deadline, and any school review or access requirements.

## Technical direction to establish

- Supported platform: a web application for a modern browser. The deployment target is still open.
- Language, framework, and data storage: ASP.NET Core MVC on .NET 11, Razor, Entity Framework Core, and SQL Server Express. Run with `dotnet run --launch-profile http`. Tests run with `dotnet test`.
- External services: verification and password-reset email use SMTP. Local settings point at `smtp.gmail.com` port 587 and `roomradar812@gmail.com`. The mailbox password is a Development user secret or the `Mail__Password` environment variable. It is not in the repository.
- The earlier stack discussion in [technical options](technical-options.md) was not the path that was built.

## Decision log

| Date | Decision | Status | Context |
|---|---|---|---|
| 2026-11-23 | Establish foundational repository guidance while keeping unknown product and stack details explicit. | Recorded | At the time, the checkout contained no application files; the supplied proposal now provides the functional scope baseline. |
| 2026-11-23 | Use the supplied RoomRadar FSD proposal v0.1 as the working functional scope reference and document team responsibilities. | Working baseline | Proposal supplied by the project owner; technical design and implementation are not yet present in this checkout. |
| 2026-11-23 | Preserve the original FSD unchanged in `docs/reference/` for shared team access. | Approved by project owner | Owner approved the PDF copy; its SHA-256 was checked against the supplied file. |
| 2026-11-23 | Utility staff and administrators supply and maintain room/class data. | Approved by project owner | The actual inventory and record fields still need to be provided. |
| 2026-11-23 | Use `Asia/Manila`; schedules must fit within 7:30 AM–9:00 PM. | Approved by project owner | Increment and endpoint handling were decided on 2026-12-14. |
| 2026-11-23 | Make FSD room/schedule details public; Broken/Unusable overrides schedule status and triggers a red alert/reschedule path for the affected scheduler if unresolved. | Approved by project owner | The 2026-12-13 design decision below is the alert channel. Repair transitions remain open. |
| 2026-11-23 | Prioritize all FSD Must requirements first; retain Should and Could requirements for future updates. | Approved by project owner | See the requirements traceability matrix and task tracker. |
| 2026-12-10 | Use the six-room S501–S506 floor map as the public app landing page; reserve sign-in for staff and beadles. | Approved by project owner | Confirmed in the current implementation request; the prototype reference still contains older eight-room and student-login flows. |
| 2026-12-10 | Require a shared confirmation dialog for staff POST actions and a five-second countdown for semester reset. | Approved by project owner | Shared modal is connected to role-dashboard POST forms; reset uses the dangerous-action countdown. |
| 2026-12-10 | Add Instructor, Beadle, and Utility role dashboards plus a two-step invitation acceptance page. | Approved by project owner | Implemented as ASP.NET Core MVC controllers and Razor views backed by in-memory placeholder data. |
| 2026-12-13 | Schedule window is 7:30 AM–9:00 PM in Asia/Manila. | Approved by project owner | Replaces the placeholder 7:00 AM–8:00 PM grid. |
| 2026-12-13 | The public floor map reads rooms and section schedules from the MVC app's SQLite database. | Approved by project owner | C# Entity Framework models in this project. A class is shown on the weekday stored for that section. |
| 2026-12-13 | Keep the interface in Razor, C#, and the project's own CSS. | Approved by project owner | No Tailwind or other frontend framework. |
| 2026-12-13 | Draw the public floor as S511, S510, S508 across the north, S501–S503 across the south, and S504 on the east. | Approved by project owner | Matches the floor-plan design. S505 and S506 remain in the sample database and are not drawn on this floor. |
| 2026-12-13 | Accept the current Razor layouts as the visual baseline and fill FE/BE behavior next. | Recorded from owner review | Do not treat in-memory instructor, beadle, or utility actions as finished features. See the implementation tracker for which tasks are layout-accepted, partial, or not started. |
| 2026-12-13 | The maintenance alert is the Broken or Unusable tile and inspector note. | Chosen by project owner | No email, banner, or other channel. Repair versus still-unusable transitions stay open. |
| 2026-12-13 | A request stays pending until Approve or Decline. There is no Stale label. | Chosen by project owner | Recorded in the design brief and in FE-005, FE-006, BE-005, and BE-006. |
| 2026-12-14 | Store rooms and section schedules in SQL Server Express (`localhost\SQLEXPRESS`, database `RoomRadar`). | Chosen by project owner | Replaces SQLite for the public map. Staff requests and beadle assignments reload from a workflow snapshot. Newly added and utility-confirmed schedules are written to the same schedule table; the imported section list is not replaced by the demo timetable. |
| 2026-12-14 | Schedule times step by the hour: 7:30 AM, then each clock hour through 9:00 PM. A class that ends at the same minute the next one starts is not an overlap. | Chosen by project owner | Touching endpoints are allowed. A range that crosses the other range is rejected. |
| 2026-12-14 | Signup uses a personal email. | Chosen by project owner | Not PUP webmail. The later decision on this date sends the verification code to that inbox. |
| 2026-12-14 | A new professor stays inactive until a utility account approves them. The first utility account is active. Later utility accounts wait. | Chosen by project owner | A main utility admin or a representative approves later utility accounts. |
| 2026-12-14 | A professor can read history for their own changes. | Chosen by project owner | Utility keeps the combined audit list. Students and beadles have no history page. |
| 2026-12-14 | A beadle can withdraw their own pending request. Removing a beadle removes that beadle's pending requests. | Chosen by project owner | There is no Stale label. |
| 2026-12-14 | Marking a room repaired makes it usable. Repaired is not a separate status. | Chosen by project owner | Broken and Unusable remain the on-screen alert. |
| 2026-12-14 | Semester reset deletes the schedule rows the public map reads, then clears in-memory schedules, requests, and locks. | Chosen by project owner | The old schedules are not restored. The empty map is where the new semester's schedules are added. A second reset leaves the map empty. The action was not run on the live database. |
| 2026-12-14 | A signed-in session lasts at most 6 hours. | Chosen by project owner | Schedules vary, so the session is not a 12-hour day. The cap is 6 hours from sign-in. |
| 2026-12-14 | A room's class detail shows the professor and subject on the left, and the section and time on the right. A schedule stores a course code that matches one subject name. | Chosen by project owner | COMP-018 is Web Development. The other codes match subjects already on the floor. |
| 2026-12-14 | The lecture and hands-on labs are S511, S510, S508, and S501 through S504, in that drawn order. | Chosen by project owner | A room shows its code, name, seats, and status. A selected class shows the professor, subject, course code, section, and time. S505, S506, and the faculty areas are faculty rooms, not labs. Classes are scheduled only in those labs. |
| 2026-12-14 | Room-use requests stay out of this release. | Chosen by project owner | A room is used for a lecture or a related class. A separate request to borrow a room for a meeting or an activity is not part of the handoff. |
| 2026-12-14 | The section and subject on a schedule are the list a professor uses. | Chosen by project owner | No separate year-and-section directory. A course code fills the subject name. That professor owns the section and subject on their schedule. |
| 2026-12-14 | A verification code is emailed to the person's inbox. | Chosen by project owner | The message is a standard sign-in code that expires in 10 minutes. Demo accounts still show the code on the verify screen. |
| 2026-12-16 | Forgot password sends a separate 10-minute code to the account email, then saves a new password of at least 8 characters. | Chosen by project owner | The reset code is not a sign-in code. Demo accounts show the code on the reset screen. A declined account cannot reset. |
| 2026-12-18 | Account creation is invitation-only. The seeded `r.bautista@pup.edu.ph` account is the System Administrator. | Chosen by project owner | There is no public registration and no separate Facilities role. The system administrator invites utility personnel. A utility account invites professors by email. A professor invites a beadle for one class. Invitations last 7 days. The raw token is not stored. There is no account-approval queue. |
| 2026-12-18 | Schedule boards follow the selected weekday. | Chosen by project owner | The status map and the instructor and utility timetables use the same day. A professor sees every class that day. Their classes are highlighted in light and dark mode. Other classes cannot be edited. A new booking is stored on the selected day. Utility personnel confirm instructor-approved room requests. The system administrator does not see that tab. The beadle timetable still reads Friday. |

## Open questions

- Which deployment target will the team approve? The app is ASP.NET Core MVC and Razor on SQL Server Express. Staff flows do not have a separate JSON API. The mailbox host and address are in `appsettings.json`. The password is supplied on the machine that sends mail.
