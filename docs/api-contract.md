# RoomRadar API contract

**Status:** The running app does not expose a JSON API. Controllers return Razor views. This page records the behavior those MVC actions follow. Items marked left out are not in this release.

## Conventions

- **Transport:** Server-rendered MVC. There is no versioned JSON base path.
- **Time values:** Schedules use `Asia/Manila`, from 7:30 AM through 9:00 PM, in hourly steps. A class is in use from its start until, but not including, its end. Touching endpoints are allowed.
- **Errors:** A same-room overlap is rejected on the form. The public map stays available when a staff page refuses the role.
- **Authentication:** Protected operations require a verified session. Do not trust role or owner IDs supplied by the browser; derive authority from the server-side identity and assignments.
- **Public responses:** Room/schedule information in the FSD is public, including professor, subject, year/section, and scheduled time. Do not include authentication credentials or verification codes.

## Roles and access

| Role | Public room browse | Manage own class schedule | Assign/manage beadles | Decide beadle proposals | Administer all rooms/status | View history |
|---|---|---|---|---|---|---|
| Student/public visitor | Yes, without sign-in | No | No | No | No | No |
| Professor | Yes | Yes | Yes, for assigned classes | Yes, for own subjects | No | Yes |
| Beadle | Yes | One-time proposals for assigned subjects only | No | No | No | No |
| Utility personnel | Yes | Administer all rooms/schedules as specified by FSD | Revoke access per FSD; detailed workflow TBD | No | Yes | Yes |
| System administrator/project team | Public browse; account verification duties TBD | No by default | Verify utility accounts per FSD; exact identity/process TBD | No by default | No by default | TBD |

Utility staff and administrators supply and maintain room/class records. The actual initial inventory, record fields, and update workflow remain TBD.

## Authentication flow

1. Professor, beadle, or utility personnel submit a personal email and password.
2. After valid credentials, send a 6-digit code to that email. Demo accounts show `482901` on the page.
3. Do not create a session until the code is verified.
4. The code lasts 10 minutes and allows 3 wrong entries. After the third failure, that code is dead. A new code can be requested. The account is not locked. Forgot password uses a separate code.
5. There is no public registration and no account-approval queue. The seeded system administrator invites utility personnel. A utility account invites professors by email. A professor invites a beadle for one class. The invitation lasts 7 days. Expired, revoked, and used invitations are rejected. The role is taken from the invitation, not from a registration form. Accepting the invitation creates an active account.
6. A session lasts 6 hours.

## Logical operations (endpoint paths and methods TBD)

| Operation | Access | Contract requirements |
|---|---|---|
| List rooms and current availability | Public | Return every in-scope room; status is Available, In Use, Broken, or Unusable. Include occupied-room details specified by the FSD. Broken/Unusable takes precedence. |
| View a room and its schedule | Public | Return public room/schedule fields only. Use Philippine time and 7:30 AM–9:00 PM schedule window. |
| Submit credentials and request code | Professor, beadle, utility | Validate credentials, deliver verification code, and do not issue an app session yet. Account activation must be checked. |
| Verify code and establish session | Professor, beadle, utility | Enforce expiry and attempt rules; create a session only after successful verification and account activation. |
| Create/update/delete schedule | Professor for own classes; utility and the system administrator for all rooms | Validate the actor, the selected weekday, the hourly window, and same-room overlap. A professor can see every class that day and can change only their own. |
| Assign/revoke beadle | Professor for own class; utility revocation per FSD | Scope assignment by subject/year/section using approved source lists. Assignment removal disables future actions; pending-request handling TBD. |
| Submit one-time change proposal | Beadle for assigned subject; professor/utility for permitted changes | Keep proposal separate from active schedule while pending. No overlap may be introduced. |
| Approve/reject beadle proposal | Responsible professor | Only one valid decision; approval applies the one-time change; rejection preserves active schedule and is recorded. Stale/concurrent decisions TBD. |
| Set/clear maintenance state | Utility personnel | Only utility personnel may set Broken/Unusable. Maintenance status overrides derived schedule status. Notify affected scheduler with red alert and provide reschedule path if unrepaired; trigger/status details TBD. |
| View schedule history | Professor and utility personnel | Include actor, timestamp, affected schedule, old/new values, and rejected attempts. Students and beadles cannot view it. Exact fields/filters TBD. |
| Semester clearing | Utility personnel | Deletes the SQL Server schedules the public map reads, then clears workflow requests and locks. There is no undo. Room-use requests are left out. |

## Conflict and approval behavior

- Reject any overlapping schedules for the same room. Touching endpoints are allowed.
- Beadle proposals do not change the active schedule while pending.
- Approval must revalidate the current schedule and conflicts before applying.
- Rejection leaves the existing schedule active and records the attempt.
- When a room becomes Broken or Unusable, that state overrides Available and In Use on the tile and in the inspector. Repaired returns the room to usable. No email is sent.

## Still open

- The deployment target.
- The mailbox password on the machine that sends mail.
