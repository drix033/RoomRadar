# RoomRadar design brief

**Status:** Filled 2026-12-13 from the Razor screens now in the app. The public floor map, login card, invitation form, and instructor, utility, and beadle workspaces are the accepted visual baseline. This brief records what those screens show and how they behave. It does not mark the matching FE or BE tasks complete. Staff writes still live in memory. Night stays out of the menu. Light and Dark remain.

## Purpose

Keep the design references, approved visual direction, screen flows, and interaction states for RoomRadar in one place. The interface supports a web application for room availability and schedule management at the South Wing, 5th floor, Main Building, PUP Santa Mesa.

## Design references

| Reference | Source/link | Useful design idea | Decision/status |
|---|---|---|---|
| RoomRadar layout set | [docs/references/png2pdf.pdf](references/png2pdf.pdf), supplied by the project owner, 2026-12-13 | Floor map, login, instructor timetable/inbox/beadles, utility locks/schedules/requests/instructors/audit, and beadle request/handover. | Accepted as the visual target. Do not copy sample class rosters over rooms that already have seed data. |
| Current Razor screens | `Views/` and `wwwroot/css/` on `feature/roomradar-frontend-design` | What this brief describes. | Recorded 2026-12-13 as the implemented baseline. |

## Visual system in the app

- **Type:** Poppins at weights 400, 500, 600, and 700, served from `wwwroot/fonts`. Fallback is Segoe UI. No font CDN.
- **Brand mark:** Crimson circle, gold star, gold ring. Header title is white. The eyebrow above the title is gold and changes per screen.
- **Light theme:** Warm paper background `#F6F4F0`, white cards, PUP crimson `#7B0D1E`, gold `#F5B82E`.
- **Dark theme:** Charcoal background `#1e1e27`, card `#28242a`, crimson `#df0139`, same gold. Saved in `localStorage` as `rr-theme`. Only `light` and `dark` are valid. A saved `midnight` value maps to dark. The theme is applied before stylesheets so navigation does not flash white.
- **Where theme lives:** Light and Dark are buttons inside the header menu. They are not on the landing page.
- **Room colors, with a text label on every tile:** Available is green. In use is rose. Broken is amber. Unusable is gray. Color is never the only cue; each tile also has an icon and a status word.
- **Actions:** Primary actions are crimson pills. Approve is green. Decline is a separate decline style. Outline buttons are the quiet alternative. Hover darkens crimson to `#6d1020` and, in dark mode, uses the red palette rather than a white wash.
- **Chrome:** The header is full width. The brand lockup sits on the left: star aligned to the title, eyebrow and subtitle sharing that text edge, Manila clock on the title row. The menu lists Instructor, Beadle, Utility, the public radar, help, reset, and sign-in or sign-out, each with an icon. The page the user is on is a solid crimson row. Workspaces use a side inset of `clamp(1.5rem, 2.2vw, 2.75rem)`.
- **Workspace tabs:** A pill row under the header, with an icon. The active tab is crimson. Inbox, My Requests, and utility Requests show a count when something is waiting.
- **Consequential posts:** A confirm dialog opens before approve, decline, booking, edit, invite, handover, and releasing a maintenance lock. The dialog names the action.

## Design direction now settled by the screens

- **Audience and context:** Students use the public floor map with no sign-in. Professors, beadles, and utility personnel sign in and land on their own workspace.
- **Public information:** A selected room shows faculty, section, subject, and time range. Display codes drop the wing prefix, so `SW5-501` is shown as `S501`.
- **Drawn floor:** North `S511`, `S510`, `S508`. South `S501`, `S502`, `S503`. East `S504`, with its top aligned to the lower hallway. Faculty room and emergency exit are labels, not rooms. `S505` and `S506` stay in the database and are not drawn.
- **Schedule display:** Times use `Asia/Manila`. The timetable runs 7:30 AM–9:00 PM. Blocks are placed by start and end minute across that window. Weekday chips are Mon–Sat. There is no Sunday chip. On a day that is not today, a room with a later class still reads Available and shows the next class as a subtitle.
- **Maintenance precedence:** Broken and Unusable override Available and In Use on the tile and in the inspector. The utility facilities panel can mark the selected room Broken or Unusable with a required reason, or release it back to available. That on-screen state is the maintenance alert. This handoff does not add email, a banner, or another delivery channel.
- **Responsive behavior in the app:** Wide screens use the blueprint floor, with the inspector in the open area and hallways taking spare height so room cards stay modest. Narrow screens switch to a corridor: south rooms, hallway, north rooms, then `S504`, plus a detail card and a collapsible schedule. Instructor schedules, utility rooms, and beadle schedule sit side by side from about 1024px. List pages such as faculty invites and the instructor beadle list stay at content height. The login card and the beadle handover card are centered. The handover tabs stay at the top left.
- **Accessibility already in the markup:** Filter and weekday groups have names. Room tiles expose pressed state. The current menu row and current weekday expose current. Form errors use an alert. Status is a word plus an icon. Focus styles follow the browser on inputs and buttons. A formal target standard is still unconfirmed.
- **Still open:** schedule increment size, and whether a class that ends exactly when another starts counts as an overlap. Those are product rules, not missing screens.

## Screen and flow inventory

| Screen/flow | Primary user | Related feature | What the screen does now | Status |
|---|---|---|---|---|
| Public floor map | Student | FE-001 | Landing page. Filters All, Available, In use, and Maintenance, each with a count. Weekday chips. Room click selects that room and fills the inspector: status, faculty, section, subject, time, and the day's class list. Non-matching filters dim tiles. Live Manila clock. | Layout accepted. Reads SQLite. |
| Sign-in and code verification | Professor / beadle / utility personnel | FE-002 | Centered card. Step 1 asks for a personal email and password, then three demo role buttons and a forgot-password link. Errors sit above the form. Step 2 asks for a 6-digit code with a countdown and names the pending person. Forgot password asks for the email, then the code and a new password. | Layout accepted. A session lasts 6 hours. |
| Instructor Status | Professor | FE-003 | Same floor map as the public page, with a "Your class" badge on the signed-in instructor's rooms. Weekday clicks change the highlighted day and the room text. | Layout accepted. Map data is still the in-memory floor for this role. |
| Instructor Schedules | Professor | FE-003 | Timetable of floor classes, 7:30 AM–9:00 PM. Selecting a block opens the inspector. Own classes can be edited: room, permanent or one-time, start, end. A second card books a room with section and subject. Empty selection says to pick a class. | Layout accepted. Bookings are in memory and default to Friday. |
| Instructor Inbox | Professor | FE-006 | Cards for room requests and beadle handovers. Primary and backup options are labeled. Approve and Decline each confirm. Empty state when nothing is waiting. The tab shows the pending count. | Layout accepted. Decisions are in memory. |
| Instructor Beadles | Professor | FE-004 | Assigned section beadles on the left. Invite panel on the right, wide enough to read the form. | Layout accepted. Assignments are in memory. |
| Beadle Schedule & Request | Beadle | FE-005 | Section timetable beside a month calendar. Hovering a date fills the request date. The request form sits with that schedule. | Layout accepted. Requests are in memory. |
| Beadle My Requests | Beadle | FE-005 | Cards for that beadle's requests. The tab shows the pending count. | Layout accepted. |
| Beadle Handover | Beadle | FE-005 | Tabs stay top left. One transfer card is centered and sits slightly above the vertical middle. | Layout accepted. |
| Utility Room Status | Utility personnel | FE-007 | Floor map with Facilities control on the right: selected room, required reason, Mark Broken, Mark Unusable, and Mark available when a lock is on. Dark mode gives that panel a crimson border and tint. | Layout accepted. Locks are in memory. |
| Utility Schedules | Utility personnel | FE-007 | Full-width timetable, 7:30 AM–9:00 PM, with All rooms, Available, In use, and Maintenance chips. Empty filter says no classrooms match. | Layout accepted. |
| Utility Requests | Utility personnel | FE-008 | Cards already marked professor-approved, with Decline and Confirm & Release. Empty state when the queue is clear. This is room-request confirmation, not a separate account-approval screen. | Layout accepted for request cards. Account approval is still open. |
| Utility Instructors | Utility personnel | FE-008 | Faculty list with "Invite pending", plus an invite form for a faculty email. | Layout accepted. Invites are in memory. |
| Utility Audit Logs | Utility personnel | FE-009 | One session list with chips All, Requests, Room status, Schedule, and Accounts. Empty state when the filter matches nothing. This is not the professor history view. | Partial. |
| Invitation | Invited staff or beadle | FE-004 | Narrow centered form. Invalid or used links say the invitation is unavailable and link back to login. Step 1 reviews the email and role, then Accept or Decline. Step 2 asks for a display name. The prototype preview toggle is not part of this screen. | Accepted as the current form. |
| Header reset | Utility personnel | FE-010 | Reset stays in the menu. There is no separate semester-clearing page. | Layout accepted. The clear itself is in memory. |

## Shared interaction states

| State | Where it shows now | Still missing |
|---|---|---|
| Available, In Use, Broken, Unusable | Floor tiles, mobile legend, inspector badge, timetable filter. Broken and Unusable win over a class in that room. The tile and inspector are the maintenance alert. | — |
| Empty | Inbox, utility requests, faculty list, audit list, timetable filter, room with no class that day. | — |
| Loading | The server sends the finished page. There is no skeleton and no page spinner. The header clock, and today's floor status, refresh in place. | — |
| Permission denied | A signed-out person, or a signed-in role opening another role's workspace, is sent to the login card. The public floor map stays open. | A separate permission page. This redirect is the state. |
| Validation error | Login, verification code, and invitation show an alert above the form. The facilities form requires a maintenance reason. | — |
| Overlap conflict | The booking or edit card stays open. The same alert used for other form errors names the room and time that already conflict. No second panel. | Whether a class that ends exactly when another starts counts as an overlap. That rule is still open in the API contract. |
| Success and confirm | Confirm dialog before booking, edit, approve, decline, invite, handover, and releasing a lock. The next paint is the same workspace. | A dedicated success screen. |
| Pending, approved, declined | Pending counts on tabs. Inbox and utility cards name the stage. Utility faculty rows say Invite pending. A request stays pending until Approve or Decline. There is no Stale label. | — |
| Theme | Light and Dark in the menu. Current page row is solid crimson. Same-mode theme hover does not add a red box on the icon. | Night. |

## Handoff checklist

- [x] Design references have a source link and review status. The owner PDF is in [docs/references/png2pdf.pdf](references/png2pdf.pdf), dated 2026-12-13.
- [x] Main role-based flows and the responsive behavior now in the app are documented.
- [x] Loading, permission denied, and overlap are represented from the screens above. Empty, validation, confirm, and the four room states are too.
- [x] A request stays pending until Approve or Decline. There is no Stale label.
- [x] Room and schedule labels on screen match the current product rules: four statuses, Broken/Unusable first, 7:30 AM–9:00 PM, Mon–Sat.
- [x] The invitation screen is the current two-step form. The prototype preview toggle is not part of this handoff.
- [x] The maintenance alert is the Broken or Unusable tile and inspector note. No other delivery channel is part of this handoff.

## Decisions

| Date | Decision | Status | Context |
|---|---|---|---|
| 2026-12-13 | Use the supplied HTML prototype as the visual target for the six screens. | Approved by project owner | Room and schedule facts still come from this app. The prototype's sample classes are not copied over. |
| 2026-12-13 | Accept the current layouts and move on to filling FE and BE behavior. | Recorded from owner review | Staff workflows remain in-memory until their backend tasks persist them. Night stays omitted. The invitation form is still simpler than the prototype. |
| 2026-12-13 | Record the screens above as the design that feature work must fit. | Recorded from the current frontend | New FE behavior uses these tabs, states, and the 7:30 AM–9:00 PM timetable. Do not add a Night theme or a second floor-map layout. |
| 2026-12-13 | Keep the invitation as the current two-step form. | Recorded from the accepted screens | The faculty/beadle preview toggle on the prototype card is not part of this handoff. |
| 2026-12-13 | Represent loading, a wrong-role visit, and an overlap with the current screens. | Recorded from the current frontend | Loading is the finished server page. A wrong role returns to the login card. An overlap uses the existing form alert. No new page or panel was added. |
| 2026-12-13 | Do not add a Stale label. A request stays pending until Approve or Decline. | Chosen by project owner | No extra state and no extra control. |
| 2026-12-13 | The maintenance alert is the Broken or Unusable state already on the room tile and in the inspector. | Chosen by project owner | No email, banner, or other delivery channel in this handoff. |
