# RoomRadar implementation tracker

**Status:** Layout review on 2026-12-13 accepted the current Razor screens as the visual baseline. The handoff briefs were rewritten the same day to the MVC app. The next work is the behavior those briefs still mark open, not another layout pass. Priorities follow the FSD and owner-approved Must-first direction. `Must` tasks define the first release; `Should` and `Could` tasks are retained for future updates. The maintenance alert is the Broken or Unusable tile and inspector note. No other channel was added.

**Design review (2026-12-13):** The public floor map, sign-in card, and instructor, beadle, and utility workspaces match the supplied layout set. Light and Dark stay in the menu. Night stays omitted. The invitation page is the current two-step form. Staff writes, approvals, invitations, and audit entries still live in `PlaceholderFloorData`. Those screens are not finished features until the matching BE tasks persist them.

**Integration note (2026-12-13):** The public floor map reads SQLite through `RoomAvailabilityService`. Instructor, beadle, and utility actions still use `PlaceholderFloorData`. The approved schedule window is 7:30 AM–9:00 PM. The instructor Status weekday control now changes the day shown on that map. Move the role workflows onto the same `Room` and `Schedule` tables next.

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
| FE-001 | Public room browser | Must (FR-008–012); maintenance alert addition | John Rafael | Layout accepted | BE-001; shared read contract |
| BE-001 | Room availability read model | Must (FR-008–012); maintenance alert addition | Backend lead | Partial — public SQLite read only | Room inventory and schedule/status rules; coordinate public fields with FE-001 via shared contract |
| FE-002 | Sign-in and session screens | Must (FR-001–004, 006–007); Should (FR-005) future | John Rafael | Layout accepted | BE-002; verified auth flow |
| BE-002 | Authentication and role authorization | Must (FR-001–004, 006–007); Should (FR-005) future | Backend lead | Not started — demo session only | Selected auth approach; account-verification actor decision |
| FE-003 | Professor schedule management | Must (FR-015–019); maintenance alert addition | John Rafael | Layout accepted | BE-003; schedule rules and API contract |
| BE-003 | Professor schedule API | Must (FR-015–019); maintenance alert addition | Backend lead | Not started — in-memory schedules | BE-002; confirmed schedule rules; does not depend on BE-004 |
| FE-004 | Beadle assignment screens | Must (FR-020–021, 025) | John Rafael | Layout accepted | BE-004; subject/year/section lists |
| BE-004 | Beadle assignment permissions | Must (FR-020–021, 025) | Backend lead | Not started — in-memory assignments | BE-002, BE-003; identity and subject model |
| FE-005 | Beadle change proposals | Must (FR-017–018, 021–024) | John Rafael | Layout accepted | BE-005; BE-004 authorization rules |
| BE-005 | Beadle change proposal handling | Must (FR-017–024) | Backend lead | Not started — in-memory requests | BE-002, BE-003, BE-004 |
| FE-006 | Professor proposal approvals | Must (FR-019, 022–024, 029) | John Rafael | Layout accepted | BE-006; proposal state contract |
| BE-006 | Approval decisions and schedule updates | Must (FR-018–019, 022–024, 029) | Backend lead | Not started — in-memory decisions | BE-002, BE-003, BE-005; audit policy |
| FE-007 | Utility room administration | Must (FR-013–014); maintenance alert addition | John Rafael | Layout accepted | BE-007; maintenance rules |
| BE-007 | Utility room and maintenance operations | Must (FR-013–014); maintenance alert addition | Backend lead | Not started — in-memory room locks | BE-002, BE-003; does not depend on account/room-use approvals |
| FE-008 | Utility account approvals (Must); room-use approvals (Should, future) | Must FR-007; Should FR-028 future | John Rafael | Layout accepted for request cards; account approval is still open | BE-008; account approval policy |
| BE-008 | Utility account approvals (Must); room-use requests (Should, future) | Must FR-007; Should FR-028 future | Backend lead | Not started | BE-002; verifier identity; room-use request flow only when scheduled as future work |
| FE-009 | Schedule change history view | Must (FR-029–030) | John Rafael | Partial — utility audit list only | BE-009; professor/utility permissions |
| BE-009 | Schedule change history | Must (FR-023, 029–030) | Backend lead | Not started | BE-002, BE-003, BE-006, BE-007, BE-008; agreed audit fields; history follows originating workflows |
| FE-010 | Semester schedule clearing flow | Should (FR-032–033), future | John Rafael | Layout accepted — reset stays in the menu | BE-010; future recovery behavior decision |
| BE-010 | Semester schedule clearing operation | Should (FR-032–033), future | Backend lead | Not started — in-memory reset | Future scope approval; recovery behavior decision |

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
