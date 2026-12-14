# RoomRadar implementation tracker

**Status:** Layout review on 2026-12-13 accepted the current Razor screens as the visual baseline. The handoff briefs were rewritten the same day to the MVC app. The next work is the behavior those briefs still mark open, not another layout pass. Priorities follow the FSD and owner-approved Must-first direction. `Must` tasks define the first release; `Should` and `Could` tasks are retained for future updates. The maintenance alert is the Broken or Unusable tile and inspector note. No other channel was added.

**Design review (2026-12-13):** The public floor map, sign-in card, and instructor, beadle, and utility workspaces match the supplied layout set. Light and Dark stay in the menu. Night stays omitted. The invitation page is the current two-step form.

**Status note (2026-12-14):** Confirmed Friday classes, maintenance locks, accounts, and history use SQL Server. Pending requests, beadles, and invites reload from the workflow snapshot. The tracker rows below are Partial only where an acceptance box is still open. Those open boxes need a product decision and are not treated as done.

**Integration note (2026-12-14):** The public floor map reads SQL Server through `RoomAvailabilityService`. Staff requests, beadle assignments, and maintenance flags reload from a workflow snapshot. The instructor, utility, and beadle Friday boards show the SQL Server classes plus pending requests. A newly added schedule, a utility-confirmed request, and later edits or removals of those rows update the SQL schedule the map reads. Unpublished sample classes stay off that board.

## Working sequence

1. Confirm remaining product rules listed in the [project brief](project-brief.md).
2. Select a stack after reviewing [technical options](technical-options.md); agree UI and API contracts.
3. Build and verify the public room availability slice.
4. Add protected Must workflows and role checks.
5. Revisit Should/Could work after the Must scope is complete.

The app is already ASP.NET Core MVC on .NET 11. Do not reopen the stack choice for this phase. Fill the tasks marked Layout accepted and Partial, then the Not started backend tasks that those screens call.

## Task tracker

| Task ID | Description | Priority | Owner | Status | Dependencies |
|---|---|---|---|---|---|
| FE-001 | Public room browser | Must (FR-008–012); maintenance alert addition | John Rafael | Partial — SQL Server map works; failed-read page still open | BE-001 |
| BE-001 | Room availability read model | Must (FR-008–012); maintenance alert addition | Backend lead | Partial — public read and Friday writes share SQL Server | Inventory fields and failed-read response |
| FE-002 | Sign-in and session screens | Must (FR-001–004, 006–007); Should (FR-005) future | John Rafael | Partial — code expiry, attempts, resend, and inactive accounts work | Session policy beyond the staff cookie |
| BE-002 | Authentication and role authorization | Must (FR-001–004, 006–007); Should (FR-005) future | Backend lead | Partial — hashed passwords and email codes | Named utility verifier |
| FE-003 | Professor schedule management | Must (FR-015–019); maintenance alert addition | John Rafael | Friday board and own-class edits are in place | — |
| BE-003 | Professor schedule API | Must (FR-015–019); maintenance alert addition | Backend lead | Confirmed Friday writes use the public schedule table | — |
| FE-004 | Beadle assignment screens | Must (FR-020–021, 025) | John Rafael | List, removal, and invitation reload | — |
| BE-004 | Beadle assignment permissions | Must (FR-020–021, 025) | Backend lead | Partial — removal clears that beadle's pending requests | Subject tied to one professor |
| FE-005 | Beadle change proposals | Must (FR-017–018, 021–024) | John Rafael | Partial — requests persist and stay pending | Subject list for that beadle |
| BE-005 | Beadle change proposal handling | Must (FR-017–024) | Backend lead | Partial — weekday clash check, withdraw, and removal | Assignment check on every proposal |
| FE-006 | Professor proposal approvals | Must (FR-019, 022–024, 029) | John Rafael | Utility confirmation publishes; decline does not replace a published class | — |
| BE-006 | Approval decisions and schedule updates | Must (FR-018–019, 022–024, 029) | Backend lead | Decisions persist; no Stale state | — |
| FE-007 | Utility room administration | Must (FR-013–014); maintenance alert addition | John Rafael | Lock matches the public map; Friday classes can be edited | — |
| BE-007 | Utility room and maintenance operations | Must (FR-013–014); maintenance alert addition | Backend lead | Locks and history are stored | — |
| FE-008 | Utility account approvals (Must); room-use approvals (Should, future) | Must FR-007; Should FR-028 future | John Rafael | Partial — Accounts tab exists | Named utility verifier |
| BE-008 | Utility account approvals (Must); room-use requests (Should, future) | Must FR-007; Should FR-028 future | Backend lead | Partial — professors wait for a utility decision | Named utility verifier |
| FE-009 | Schedule change history view | Must (FR-029–030) | John Rafael | Professor history and utility audit read the same table | — |
| BE-009 | Schedule change history | Must (FR-023, 029–030) | Backend lead | Changes and rejected attempts are stored | — |
| FE-010 | Semester schedule clearing flow | Should (FR-032–033), future | John Rafael | Menu action confirms and reports the clear | Recovery behavior |
| BE-010 | Semester schedule clearing operation | Should (FR-032–033), future | Backend lead | Clear deletes the public schedules | Recovery and repeat-post behavior |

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
