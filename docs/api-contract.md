# RoomRadar API contract

**Status:** Draft for team review. This is a logical contract derived from the FSD and owner-approved clarifications. It is not an approved endpoint list or implementation evidence. Marked `TBD` behavior must be agreed before implementation.

## Conventions

- **Transport:** HTTP with JSON is a proposal; confirm it with the selected architecture.
- **Base path/versioning:** TBD.
- **Time values:** Interpret schedules in `Asia/Manila`; exact wire format and inclusivity of schedule boundaries are TBD.
- **Error envelope and status codes:** TBD. A same-room schedule overlap must be rejected; suggested conflict response `409` is illustrative only.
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

1. Professor, beadle, or utility personnel submit email and password.
2. After valid credentials, send a verification code to the registered PUP email.
3. Do not create an authenticated application session until the code is verified.
4. The FSD requires a 5–10 minute code validity range and at most three failed entries per code; after the third failure, invalidate that code and allow a new request without locking the account. Exact lifetime and delivery provider are TBD.
5. Professor accounts remain inactive until utility approval. Utility personnel remain inactive until system-administrator/project-team verification; define that actor and flow.
6. Twelve-hour session expiration is FSD Should priority and is future scope under the Must-first plan.

## Logical operations (endpoint paths and methods TBD)

| Operation | Access | Contract requirements |
|---|---|---|
| List rooms and current availability | Public | Return every in-scope room; status is Available, In Use, Broken, or Unusable. Include occupied-room details specified by the FSD. Broken/Unusable takes precedence. |
| View a room and its schedule | Public | Return public room/schedule fields only. Use Philippine time and 7:30 AM–9:00 PM schedule window. |
| Submit credentials and request code | Professor, beadle, utility | Validate credentials, deliver verification code, and do not issue an app session yet. Account activation must be checked. |
| Verify code and establish session | Professor, beadle, utility | Enforce expiry and attempt rules; create a session only after successful verification and account activation. |
| Create/update/delete schedule | Professor for own classes; utility for all rooms | Validate actor permissions, schedule type, allowed time window, and same-room overlap. Exact fields and recurrence model TBD. |
| Assign/revoke beadle | Professor for own class; utility revocation per FSD | Scope assignment by subject/year/section using approved source lists. Assignment removal disables future actions; pending-request handling TBD. |
| Submit one-time change proposal | Beadle for assigned subject; professor/utility for permitted changes | Keep proposal separate from active schedule while pending. No overlap may be introduced. |
| Approve/reject beadle proposal | Responsible professor | Only one valid decision; approval applies the one-time change; rejection preserves active schedule and is recorded. Stale/concurrent decisions TBD. |
| Set/clear maintenance state | Utility personnel | Only utility personnel may set Broken/Unusable. Maintenance status overrides derived schedule status. Notify affected scheduler with red alert and provide reschedule path if unrepaired; trigger/status details TBD. |
| View schedule history | Professor and utility personnel | Include actor, timestamp, affected schedule, old/new values, and rejected attempts. Students and beadles cannot view it. Exact fields/filters TBD. |
| Room-use request and semester clearing | Future scope | Both are Should requirements and are outside the Must-first release; define workflows before implementation. |

## Conflict and approval behavior

- Reject any overlapping schedules for the same room. Exact treatment of touching endpoints and recurring-week comparisons is TBD.
- Beadle proposals do not change the active schedule while pending.
- Approval must revalidate the current schedule and conflicts before applying.
- Rejection leaves the existing schedule active and records the attempt.
- When a room becomes Broken/Unusable, that state overrides Available/In Use. The affected scheduler gets a red alert and a reschedule path if repair remains pending. Email versus in-app alert, timing, repair completion, and cancellation behavior need agreement.

## Decisions required before implementation

- Base path, versioning, request/response envelope, error schema, pagination, and timestamp serialization.
- Exact schedule fields, recurrence rules, increments, boundary inclusivity, and conflict error response.
- Exact OTP lifetime/provider, account-verification actor, resend limits, and session policy.
- Public read fields and initial inventory source.
- Maintenance-alert channel/timing, repaired/unrepaired states, and reschedule transitions.
- Beadle assignment-removal effect on pending proposals; stale approval and duplicate request behavior.
- API/database design after the team selects the technical stack.
