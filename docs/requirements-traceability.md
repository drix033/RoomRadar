# FSD requirements traceability

This matrix preserves the requirement IDs and Must/Should/Could priorities from the original FSD v0.1 in [`reference/Room-Radar-FSD-Project-Proposal.pdf`](reference/Room-Radar-FSD-Project-Proposal.pdf). Coverage below describes the ASP.NET Core MVC app on SQL Server Express. `Implemented` means the running app does that behavior. `Left out` means the project owner kept it out of this release.

| Requirement ID | FSD requirement (concise source summary) | Priority | Product spec | Handoffs | Coverage |
|---|---|---|---|---|---|
| FR-001 | Authenticate users before edit, approval, and history functions. | Must | Sign-in and roles | FE-002, BE-002, FE/BE-009 | Implemented. A wrong role returns to the sign-in card. Professors see their own history. Utility sees the combined list. |
| FR-002 | Send an email verification code after valid email/password credentials. | Must | Sign-in and roles | FE-002, BE-002 | Implemented. The code goes to the personal email. Demo accounts show `482901` instead of sending mail. |
| FR-003 | Accept a verification code only within 5–10 minutes. | Must | Sign-in and roles | FE-002, BE-002 | Implemented. The code expires in 10 minutes. |
| FR-004 | After three wrong entries, invalidate the code and allow a new one without account lockout. | Must | Sign-in and roles | FE-002, BE-002 | Implemented. Three tries, then a new code. The account is not locked. |
| FR-005 | End a signed-in session after 12 hours. | Should | Sign-in and roles | FE-002, BE-002 | Owner decision: a session lasts 6 hours, not 12. |
| FR-006 | Never store passwords in plain text. | Must | Sign-in and roles | FE-002, BE-002 | Implemented. Passwords and codes are stored as hashes. |
| FR-007 | Keep professor accounts inactive until utility approval; keep utility accounts inactive until system-administrator verification. | Must | Sign-in and roles; schedule/admin workflows | FE/BE-002, FE/BE-008 | Implemented as invitations. The seeded system administrator invites utility personnel. A utility account invites professors. There is no account-approval queue. Utility personnel confirm instructor-approved room requests. |
| FR-008 | Let students view room status/details without signing in. | Must | Public room browsing | FE-001, BE-001 | Implemented. |
| FR-009 | Show every room on South Wing, 5th floor, with one of four statuses. | Must | Public room browsing | FE-001, BE-001 | Implemented for the seven lecture labs. Faculty rooms are not labs. |
| FR-010 | For an occupied room, show professor, year/section, subject, and time range. | Must | Public room browsing | FE-001, BE-001 | Implemented. The course code is shown under the subject. |
| FR-011 | Automatically change status at schedule start/end. | Must | Public room browsing | FE-001, BE-001 | Implemented. Asia/Manila. A class is in use from its start until, but not including, its end. |
| FR-012 | Show Available when no class is scheduled at the current time. | Must | Public room browsing | FE-001, BE-001 | Implemented. After the last class on the current day, the short status is Free now. |
| FR-013 | Only utility personnel can set a room Broken or Unusable. | Must | Schedule and approval workflows | FE-007, BE-007 | Implemented. Repaired returns the room to usable. The alert is the tile and inspector note. |
| FR-014 | Let utility personnel create, edit, and delete schedules for all rooms. | Must | Schedule and approval workflows | FE-007, BE-007 | Implemented for the lecture labs on the selected weekday, using the hourly window and the touching-endpoint rule. |
| FR-015 | Let professors edit schedules for their own classes. | Must | Schedule and approval workflows | FE-003, BE-003 | Implemented. The board shows every class for the selected day. A professor edits only their own classes. |
| FR-016 | Restrict fixed weekly schedule changes to professors and utility personnel. | Must | Schedule and approval workflows | FE/BE-003, FE/BE-007 | Implemented. Permanent and one-time edits are separate choices on the schedule form. |
| FR-017 | Permit professors, utility personnel, and beadles to make one-time schedule changes. | Must | Schedule and approval workflows | FE/BE-003, FE/BE-005, FE/BE-007 | Implemented. A beadle request stays pending until the professor approves it and utility confirms it. |
| FR-018 | Block overlapping schedules in the same room for all users. | Must | Schedule and approval workflows | FE/BE-003, FE/BE-005, FE/BE-007 | Implemented. Touching endpoints are allowed. A crossing range is rejected. |
| FR-019 | Apply approved schedule changes immediately. | Must | Schedule and approval workflows | FE-003/006, BE-003/006 | Implemented. Utility confirmation writes the row the public map reads. |
| FR-020 | Let professors assign beadles by subject, year, and section from predefined lists. | Must | Schedule and approval workflows | FE-004, BE-004 | Implemented. The schedule's section and subject are the list. There is no separate year-and-section directory. |
| FR-021 | Restrict beadle actions to assigned subjects. | Must | Schedule and approval workflows | FE/BE-004, FE/BE-005 | Implemented. |
| FR-022 | Require professor approval for every beadle change; never auto-approve. | Must | Schedule and approval workflows | FE/BE-005, FE/BE-006 | Implemented. |
| FR-023 | On rejection, retain the existing schedule and record the rejected attempt. | Must | Schedule and approval workflows | FE/BE-006, FE/BE-009 | Implemented. Decline does not replace a published class. The attempt is stored. |
| FR-024 | Show pending changes only to beadles, professors, and utility personnel. | Must | Schedule and approval workflows | FE/BE-005, FE/BE-006, BE-002 | Implemented. The public map does not show a request until utility confirms it. |
| FR-025 | Let professors and utility personnel remove beadle access. | Must | Schedule and approval workflows | FE-004, BE-004, FE/BE-007 | Implemented. Utility can remove any beadle. Removal also removes that beadle's pending requests. |
| FR-026 | Let a beadle transfer permissions to a successor with professor approval. | Should | Beadle handover | FE-005, BE-005 | Implemented. Approval moves the subject to the classmate and removes it from the current beadle. The beadle cannot use their own email. |
| FR-027 | Allow a professor to permit permanent beadle changes, still subject to approval. | Could | Future scope | None | Left out of this release. |
| FR-028 | Allow room-use requests; a beadle request goes to professor approval before utility approval. | Should | Left out | FE-008, BE-008 | Left out. Labs are for a lecture or a related class. |
| FR-029 | Record every schedule change/rejected attempt with actor, old/new values, and time. | Must | Schedule and approval workflows | FE/BE-006, FE/BE-009 | Implemented in `ChangeLogs`. |
| FR-030 | Limit history visibility to professors and utility personnel. | Must | Schedule and approval workflows | FE-009, BE-009, BE-002 | Implemented. Students and beadles have no history page. |
| FR-031 | Email affected users when a schedule change is applied. | Should | Future scope | None | Left out of this release. |
| FR-032 | Let utility personnel clear all schedules at semester start. | Should | Semester reset | FE-010, BE-010 | Implemented. The clear deletes the public schedules and does not restore them. It has not been run on the current database. |
| FR-033 | Let utility personnel undo/redo semester clearing. | Should | Future scope | FE-010, BE-010 | Left out. There is no undo. |

## Owner-approved addition beyond FSD

| Owner decision | Product spec | Handoffs | Coverage |
|---|---|---|---|
| Broken/Unusable overrides schedule-derived status; notify the affected scheduler with a red alert and provide a reschedule path if repair is still pending. | Public room browsing; schedule and approval workflows | FE-001, BE-001, FE/BE-003, FE/BE-007 | Implemented as the Broken or Unusable tile and inspector note. Repaired returns the room to usable. No email or banner was added. |

## Coverage summary

- All source FR IDs are represented here; source priorities are retained.
- Must requirements in this table are implemented in the MVC app, with the owner decisions recorded in the project brief: personal email, a 10-minute code, a 6-hour session, seven lecture labs, hourly times, and touching endpoints.
- FR-027, FR-028, FR-031, and FR-033 stay out of this release. FR-032 is implemented and has no undo.
- The 20 FE/BE briefs describe the same behavior. There is no separate JSON API.
