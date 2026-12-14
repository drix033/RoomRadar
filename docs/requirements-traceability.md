# FSD requirements traceability

This matrix preserves the requirement IDs and Must/Should/Could priorities from the original FSD v0.1 in [`reference/Room-Radar-FSD-Project-Proposal.pdf`](reference/Room-Radar-FSD-Project-Proposal.pdf). It maps documentation coverage only. Every implementation status is **Not Started** because this repository has no application source.

The project owner approved a Must-first release. Should and Could requirements stay visible below as future scope. `Partial` means the current specification or task briefs do not yet express every source detail; it does not imply working software.

| Requirement ID | FSD requirement (concise source summary) | Priority | Product spec | Handoffs | Coverage |
|---|---|---|---|---|---|
| FR-001 | Authenticate users before edit, approval, and history functions. | Must | Sign-in and roles | FE-002, BE-002, FE/BE-009 | Partial: privileged history access needs role-specific coverage. |
| FR-002 | Send an email verification code after valid email/password credentials. | Must | Sign-in and roles | FE-002, BE-002 | Covered in current docs. |
| FR-003 | Accept a verification code only within 5–10 minutes. | Must | Sign-in and roles | FE-002, BE-002 | Covered as source range; exact configured value open. |
| FR-004 | After three wrong entries, invalidate the code and allow a new one without account lockout. | Must | Sign-in and roles | FE-002, BE-002 | Partial: resend/rate-limit details remain open. |
| FR-005 | End a signed-in session after 12 hours. | Should | Sign-in and roles | FE-002, BE-002 | Future scope; not part of Must-first release. |
| FR-006 | Never store passwords in plain text. | Must | Sign-in and roles | FE-002, BE-002 | Partial: add explicit storage/control acceptance evidence before build. |
| FR-007 | Keep professor accounts inactive until utility approval; keep utility accounts inactive until system-administrator verification. | Must | Sign-in and roles; schedule/admin workflows | FE/BE-002, FE/BE-008 | A main utility admin or a representative approves a later utility account. |
| FR-008 | Let students view room status/details without signing in. | Must | Public room browsing | FE-001, BE-001 | Covered in scope. |
| FR-009 | Show every room on South Wing, 5th floor, with one of four statuses. | Must | Public room browsing | FE-001, BE-001 | Covered for the seven lecture labs. Faculty rooms are not labs. |
| FR-010 | For an occupied room, show professor, year/section, subject, and time range. | Must | Public room browsing | FE-001, BE-001 | Covered; owner confirmed room/schedule details are public. |
| FR-011 | Automatically change status at schedule start/end. | Must | Public room browsing | FE-001, BE-001 | Asia/Manila. A class is in use from its start until, but not including, its end. |
| FR-012 | Show Available when no class is scheduled at the current time. | Must | Public room browsing | FE-001, BE-001 | Covered in scope; add explicit acceptance case. |
| FR-013 | Only utility personnel can set a room Broken or Unusable. | Must | Schedule and approval workflows | FE-007, BE-007 | Partial: maintenance override behavior owner-approved; full transitions pending. |
| FR-014 | Let utility personnel create, edit, and delete schedules for all rooms. | Must | Schedule and approval workflows | FE-007, BE-007 | Covered in summary; exact fields and write rules remain open. |
| FR-015 | Let professors edit schedules for their own classes. | Must | Schedule and approval workflows | FE-003, BE-003 | Covered in scope. |
| FR-016 | Restrict fixed weekly schedule changes to professors and utility personnel. | Must | Schedule and approval workflows | FE/BE-003, FE/BE-007 | Partial: distinguish recurring edits from one-time changes in detailed acceptance criteria. |
| FR-017 | Permit professors, utility personnel, and beadles to make one-time schedule changes. | Must | Schedule and approval workflows | FE/BE-003, FE/BE-005, FE/BE-007 | Partial: all permitted one-time paths need explicit workflow coverage. |
| FR-018 | Block overlapping schedules in the same room for all users. | Must | Schedule and approval workflows | FE/BE-003, FE/BE-005, FE/BE-007 | Covered; conflict boundaries and response contract open. |
| FR-019 | Apply approved schedule changes immediately. | Must | Schedule and approval workflows | FE-003/006, BE-003/006 | Partial: direct edits and approved proposal cases need separate acceptance. |
| FR-020 | Let professors assign beadles by subject, year, and section from predefined lists. | Must | Schedule and approval workflows | FE-004, BE-004 | Partial: year/section and predefined-list source not explicit in briefs. |
| FR-021 | Restrict beadle actions to assigned subjects. | Must | Schedule and approval workflows | FE/BE-004, FE/BE-005 | Covered in scope. |
| FR-022 | Require professor approval for every beadle change; never auto-approve. | Must | Schedule and approval workflows | FE/BE-005, FE/BE-006 | Covered in scope. |
| FR-023 | On rejection, retain the existing schedule and record the rejected attempt. | Must | Schedule and approval workflows | FE/BE-006, FE/BE-009 | Partial: rejected-attempt history fields need explicit mapping. |
| FR-024 | Show pending changes only to beadles, professors, and utility personnel. | Must | Schedule and approval workflows | FE/BE-005, FE/BE-006, BE-002 | Partial: visibility restrictions need to be explicit in API/UI acceptance. |
| FR-025 | Let professors and utility personnel remove beadle access. | Must | Schedule and approval workflows | FE-004, BE-004, FE/BE-007 | Partial: utility revocation is not clear in current assignment briefs. |
| FR-026 | Let a beadle transfer permissions to a successor with professor approval. | Should | Beadle handover | FE-005, BE-005 | Professor approval moves the subject to the classmate and removes it from the current beadle. |
| FR-027 | Allow a professor to permit permanent beadle changes, still subject to approval. | Could | Future scope | None | Uncovered; retained for future updates, not assigned. |
| FR-028 | Allow room-use requests; a beadle request goes to professor approval before utility approval. | Should | Left out | FE-008, BE-008 | Left out by the project owner. Labs are for a lecture or a related class. |
| FR-029 | Record every schedule change/rejected attempt with actor, old/new values, and time. | Must | Schedule and approval workflows | FE/BE-006, FE/BE-009 | Partial: required fields need explicit acceptance and storage policy. |
| FR-030 | Limit history visibility to professors and utility personnel. | Must | Schedule and approval workflows | FE-009, BE-009, BE-002 | Partial: FE-009 must include professor access and exclude student/beadle access. |
| FR-031 | Email affected users when a schedule change is applied. | Should | Future scope | None | Uncovered; retained for future updates, not assigned. |
| FR-032 | Let utility personnel clear all schedules at semester start. | Should | Future scope | FE-010, BE-010 | Future scope; not part of Must-first release. |
| FR-033 | Let utility personnel undo/redo semester clearing. | Should | Future scope | FE-010, BE-010 | Future scope; recovery behavior needs a future specification. |

## Owner-approved addition beyond FSD

| Owner decision | Product spec | Handoffs | Coverage |
|---|---|---|---|
| Broken/Unusable overrides schedule-derived status; notify the affected scheduler with a red alert and provide a reschedule path if repair is still pending. | Public room browsing; schedule and approval workflows | FE-001, BE-001, FE/BE-003, FE/BE-007 | Approved behavior; notification channel, trigger timing, repair state, and transition details remain open. This addition has no FSD FR ID. |

## Coverage summary

- All source FR IDs are represented here; source priorities are retained.
- The approved current-release focus is all Must requirements. Should/Could items remain future scope, not silently removed.
- Missing or partial Must coverage is called out per row. The team should complete those acceptance details before marking related tasks ready.
- The 20 existing FE/BE tasks cover the main feature groups, but this matrix identifies requirements with no task or only partial task coverage.
