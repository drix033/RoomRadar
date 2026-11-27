# RoomRadar MVC working conventions

**Status:** Active conventions for the ASP.NET Core MVC implementation. Companion to the [MVC architecture](mvc-architecture.md). Adopt them alongside the [contributor guidance](../AGENTS.md) and the [development playbook](../Playbook.md).

Use this page when writing review comments, preparing a demo, and checking whether a feature is actually finished.

## Controller rules

- One controller per feature area: `HomeController`, `RoomsController`, and later `SchedulesController`, `ProposalsController`, `ApprovalsController`, `HistoryController`, `AccountsController`.
- Actions do three things in order: validate input, call a service, choose a response. If an action needs several paragraphs of comments, the logic belongs in a service.
- Take identity and role from the server-side session only. Ignore any role, professor ID, beadle ID, or approval flag arriving in form data or the query string.
- Return the right result explicitly: `View(viewModel)` for pages, `RedirectToAction` after a successful write, `NotFound()` for unknown or out-of-scope records, `Forbid()` for a role that may not act, and a validation re-render with `ModelState` errors on bad input.
- Inject services through the constructor; do not instantiate `AppDbContext` directly in a controller.
- Keep actions thin: no LINQ against `AppDbContext`, no HTML strings.

## Service and model rules

- `Models/` holds entities and validation attributes; `Services/` holds rules and queries.
- Business rules live in one place: 7:30 AM–9:00 PM window in `Asia/Manila`, no overlapping schedules for the same room, pending proposals do not alter the active schedule, Broken/Unusable outranks schedule status, rejected attempts are recorded.
- Use intention-revealing service methods (`GetOverviewAsync`, `GetDetailsAsync`, later `ProposeChangeAsync`, `ApproveProposalAsync`) rather than leaking queries to controllers.
- Writes that produce history happen in one transaction: the schedule change and its history entry commit together or not at all.
- Enforce the overlap rule in the service and, when the write path is built, with a database-level guard that survives concurrent requests.
- EF Core mapping belongs in `AppDbContext.OnModelCreating`; schema changes go through a migration (`dotnet ef migrations add ...`), never manual database edits.
- Never store secrets or plain-text passwords; use ASP.NET Core Identity's password hashing or an approved equivalent.
- Nothing in a service or entity may depend on `HttpContext` or render output.

## View rules

- Razor views are typed with `@model`; they receive prepared view models and render them. No database access, no role checks, no status computation.
- Every list and detail screen accounts for its states: default, empty, error, permission denied, and - where the workflow has them - pending, rejected, and conflict. Harvey owns the approved presentation; the view implements it.
- Use tag helpers (`asp-action`, `asp-route-id`, `asp-controller`) instead of hard-coded URLs so routes stay centralised.
- Razor encodes output by default; do not bypass it with `Html.Raw` unless the content is trusted and the reason is documented.
- Keep layout, navigation, and repeated fragments in `Views/Shared`. Avoid duplicating status badges or time formatting across pages.
- If a view needs data it was not given, fix the controller/service; do not reach into `AppDbContext` from the template.

## Routing, middleware, and configuration

- Routing lives in `Program.cs` as the conventional `{controller=Home}/{action=Index}/{id?}` pattern. Add attribute routes only for endpoints the convention cannot express.
- Register services in `Program.cs`; keep feature logic out of it.
- Apply authentication and role gates in the pipeline/authorization policies, then re-check record ownership in the service. Middleware answers "may this role act?"; the service answers "may this actor act on this record?".
- Keep `Asia/Manila` handling, the schedule window, session lifetime, and mail settings in configuration or a single service constant, not scattered through code.
- Store connection strings and secrets in `appsettings.Development.json`/User Secrets locally and environment configuration in deployment; never commit real credentials.
- Rate-limit sign-in and verification-code requests when those endpoints exist.

## Testing expectations

Run checks with the repository's real commands:

```bash
dotnet build
dotnet test
```

Minimum per feature slice:

- **Rule/service tests:** each business rule and boundary the brief names - class start and end, the 7:30 AM and 9:00 PM edges, overlap with touching and nested ranges, maintenance override, pending versus approved effect on the active schedule, rejected-attempt history fields.
- **Controller/view tests:** once write workflows exist, cover the allowed path and at least one denied path per role.
- **Public access test:** room browser works with no session and returns only approved public fields.

A passing unit test on a stub is not evidence that the end-to-end feature works. Report what was actually run.

## Review checklist

Copy this into the pull-request or handoff note and answer each line.

- [ ] The change belongs to a named task in the [implementation plan](implementation-plan.md), and its brief acceptance criteria are met.
- [ ] Controllers, services/models, and views each contain only their own layer's work.
- [ ] Authorization is enforced server-side for every action, including direct URL access, not only hidden in the UI.
- [ ] Same-room overlap, schedule window, `Asia/Manila`, and maintenance precedence are enforced in the service/model and covered by a test.
- [ ] Writes that should record history do so in the same transaction.
- [ ] Views handle empty, error, permission-denied, and workflow states, and render through Razor without raw HTML injection.
- [ ] Schema changes are in a migration; no manual database edits are required to run the app.
- [ ] No secrets, real personal data, or credentials were added to the repository.
- [ ] `dotnet build` and `dotnet test` were run and their actual result recorded; anything unverified is stated as such.
- [ ] Documentation that the change affects - product spec, API contract, design brief, task brief - is updated or explicitly left unchanged with a reason.

## Definition of done

A feature slice is done when its controller, service/model, view, and tests exist; its Must requirement IDs are satisfied per the [traceability matrix](requirements-traceability.md); denied and failure paths were exercised; and the verification evidence is recorded in the implementation plan. A mockup, API stub, or seeded demo screen does not count as done.

## Project commands

```bash
dotnet run                  # start the web app (http://localhost:5144)
dotnet build                # compile the solution
dotnet test                 # run xUnit tests
dotnet ef migrations add <Name> --output-dir Data/Migrations
dotnet ef database update   # usually unnecessary; the app migrates on startup
```

Migrations and sample seed data are applied automatically when the app starts, so a fresh checkout runs without manual database setup.

## Known gaps to close with the team

- Authentication and role authorization do not exist yet.
- Schedule writes, overlap enforcement, approvals, and history are not implemented.
- The sample seed inventory is placeholder data, not the confirmed room list.
- Schedule boundary inclusivity (start/end) remains a product decision; the code currently treats the start as inclusive and the end as exclusive.
- No integration tests or browser tests exist yet.
