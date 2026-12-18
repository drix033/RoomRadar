# RoomRadar team guide

This guide assigns the four project roles and describes how work moves between them. It uses the supplied **RoomRadar Functional Specification Document, version 0.1** as the working functional scope reference. The proposal describes a first-release web application for the South Wing, 5th floor, Main Building, PUP Santa Mesa. It is a proposal, not evidence that any feature has been implemented or tested.

For the project summary and unresolved details, see the [project brief](project-brief.md). The [implementation tracker](implementation-plan.md) holds priorities, owners, dependencies, and status; the [traceability matrix](requirements-traceability.md) maps all FSD requirement IDs. The original proposal is preserved in [`reference/`](reference/Room-Radar-FSD-Project-Proposal.pdf). For repository-wide working expectations, see [AGENTS.md](../AGENTS.md).

## Team roles

| Person | Lead area | Owns | Coordinates with |
|---|---|---|---|
| You | Backend | Server-side behavior, data model, authentication and role checks, schedule rules, overlap prevention, approval handling, audit history, and backend verification. | John Rafael on API contracts and integration; Harvey on data and states the UI must represent; Lowen on accurate technical claims for the pitch. |
| Harvey | UI/UX | User flows, page structure, visual direction, responsive behavior, interaction states, and design review. | John Rafael on design handoff and implementation states; you on permissions, data, and error states; Lowen on demo clarity. |
| John Rafael | Frontend | Browser application, accessible responsive screens, client-side validation and state, and integration with the agreed backend API. | Harvey on design and interaction details; you on API contracts, auth, permissions, and error behavior; Lowen on the demo path. |
| Lowen | Pitching | Pitch narrative, presentation materials, speaking roles, rehearsal, and the accuracy of claims shown to an audience. | The whole team for scope and demo walkthrough; you and John Rafael to confirm what actually works; Harvey to align screenshots and visuals with the interface. |

### Decision ownership

- Product scope and changes belong to the team. The FSD is the current reference; raise unclear or conflicting requirements before building around them.
- Harvey leads visual and interaction design. John Rafael owns the frontend implementation. Confirm significant deviations together before implementation.
- You lead backend and data decisions. Record decisions that affect the API or data model before dependent frontend work proceeds.
- Lowen owns the pitch, but implementation, security, and readiness claims must be checked by the person responsible for that work.
- Everyone may identify risks and propose changes. A role lead is accountable for their deliverable, not a gatekeeper for unrelated decisions.

## Product scope to keep in view

The running app is a **web application** for the South Wing, 5th floor, Main Building, PUP Santa Mesa. These are the capabilities in this release:

- Students browse the seven lecture labs and, when a room is in use, its professor, section, subject, course code, and time without signing in.
- Professors, beadles, and utility personnel sign in with a personal email and password, then a 6-digit code. The code lasts 10 minutes and allows 3 tries. A session lasts 6 hours. Forgot password uses a separate code. Demo accounts show `482901`. There is no public registration.
- The seeded `r.bautista@pup.edu.ph` account is the System Administrator. That account invites utility personnel. A utility account invites professors by email. A professor invites a beadle for one class. Invitations last 7 days. There is no account-approval queue. Demo sign-in also includes utility `l.santos@pup.edu.ph` and professors Prof. D. Reyes and Prof. J. Navarro.
- Utility personnel manage lab schedules for the selected weekday, mark rooms Broken or Unusable, confirm instructor-approved room requests, review change history, and clear schedules at semester start. The system administrator does not see the Requests tab. Room-use requests are not in this release.
- Professors see every class for the selected weekday. Their own classes are highlighted in light and dark mode. They edit only those classes, book on that day, assign or remove beadles, and approve or reject beadle requests.
- Beadles request a room only for an assigned subject, with an optional Option 2 calendar. A request stays pending until the professor approves it and utility confirms it. Rejection leaves the published class in place and is recorded. A handover moves the subject to a classmate and cannot use the beadle’s own email.
- Overlapping bookings in the same room are rejected. A class that ends when the next one starts is allowed. Times run 7:30 AM–9:00 PM in `Asia/Manila`, in hourly steps. Broken and Unusable override a class on the tile and in the inspector. Repaired returns the room to usable.

Other wings, floors, and a mobile application stay out. Schedule-change emails, permanent beadle replacement outside handover, and undoing a semester reset also stay out. See the [project brief](project-brief.md).

## How to work together

### Agree the shared contract first

Before John Rafael builds screens that depend on backend behavior, you and John Rafael agree on the API contract: endpoints, request and response examples, authentication requirements, role permissions, validation errors, and pending/approved/rejected states. Record it once in `docs/api-contract.md` when settled. Until then, mark examples as drafts.

Harvey provides the frontend team with screen flows and states, including loading, empty, validation, permission denied, overlap conflict, pending approval, rejection, and success. John Rafael flags any design state that the API cannot represent. You explain the backend state and propose a contract adjustment; Harvey decides how that state is presented.

### Suggested sequence

1. **Align:** Read the proposal, confirm Must/Should/Could scope, record open questions, and select the stack and delivery target as a team.
2. **Design the contract:** You and John Rafael agree on the backend/frontend boundary. Harvey maps the core student, professor, beadle, and utility-personnel flows.
3. **Build a thin end-to-end slice:** Start with student room browsing plus the backend read model and real room/status data shape. Connect both sides before expanding into protected schedule editing.
4. **Add protected workflows:** Implement sign-in and role permissions, professor schedule edits, beadle requests and approval, and utility-personnel administration with conflict handling and history.
5. **Rehearse the real product:** Lowen prepares a concise walkthrough using the working build and checks every feature claim with its owner. The team records unimplemented items as limitations or future work.

## Handoffs and completion

- **You to John Rafael:** API contract, auth expectations, role-specific capabilities, validation errors, and behavior when a schedule overlaps or a request is pending/rejected.
- **Harvey to John Rafael:** approved flow or screen reference, component behavior, responsive expectations, and the complete set of relevant UI states.
- **John Rafael to Harvey and you:** implemented screens, mismatches with the design or API, and reproducible integration issues.
- **Builders to Lowen:** working demo path, current implementation evidence, known limits, and claims that must not be made.
- **Lowen to the team:** pitch draft, demo sequence, questions needing evidence, and any claim that needs correction or qualification.

A feature is ready to present when its expected behavior is agreed, the responsible builder can demonstrate it, relevant permission and failure paths are considered, and verification evidence is recorded. A mockup, API stub, or proposal statement is not proof of a working feature.

## Keep the repository tidy

Use one canonical home for each kind of information. Link to it instead of copying the same decisions or facts into multiple documents.

| File | Purpose | Owner |
|---|---|---|
| `README.md` | Short project introduction and links to essential docs. | Team; backend lead maintains project status links. |
| `docs/project-brief.md` | Scope summary, open questions, and decisions that affect the project. | Team; backend lead keeps technical decisions current. |
| `docs/team-guide.md` | Roles, ownership, collaboration, and document map. | Team. |
| `docs/product-spec.md` | Working requirements, priorities, and acceptance criteria derived from the FSD and owner decisions. | Team; backend lead coordinates. |
| `docs/implementation-plan.md` | Canonical task tracker: priority, owner, status, dependencies, and verification evidence. | Backend lead coordinates; each owner updates evidence. |
| `docs/requirements-traceability.md` | FSD requirement IDs mapped to product specification and handoff coverage. | Team; backend lead coordinates. |
| `handoff/FE-xxx-*.md`, `handoff/BE-xxx-*.md` | Feature briefs with scope, dependencies, acceptance criteria, and handoff evidence. | Relevant frontend/backend owner. |
| `docs/design-brief.md` | UI/UX direction, design references, flows, and design decisions. | Harvey. |
| `docs/api-contract.md` | Draft logical contract; make it final only after frontend/backend agreement. | You and John Rafael. |
| `docs/technical-options.md` | Nonbinding stack recommendation and options for team discussion. | Backend lead with John Rafael. |
| `docs/project-brief.md` | Canonical project decisions and unresolved questions; do not create a duplicate decision log. | Team; backend lead keeps current. |
| `pitch/` | Final deck or presentation source and rehearsal notes, if the team keeps them in this repository. | Lowen. |

Do not create empty planning files just to complete the list. Keep the supplied proposal unchanged as the source input; derive concise implementation requirements into `docs/product-spec.md` rather than copying it into several places. Never commit passwords, access codes, private email data, or real account credentials.

## Working notes

- Separate a **proposal requirement**, **team decision**, **assumption**, and **verified implementation** in documents and presentations.
- When a proposal detail is ambiguous, record the question in the project brief and ask the team. Do not let frontend and backend independently invent different behavior.
- Keep task status in one implementation plan. A pitch checklist or personal notes should link to it rather than becoming a second status tracker.
- Keep pitch slides readable and concise; place supporting facts and caveats in speaker notes or a linked reference instead of duplicating large research blocks in the repository.
