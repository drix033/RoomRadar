# RoomRadar MVC architecture

**Status:** Implemented setup for the MVC final project. RoomRadar uses **ASP.NET Core MVC (C#, .NET 11)** with Razor views, EF Core and SQLite for local data, and xUnit tests. The layering, folder layout, and rules below match the code in this repository; update this document together with any structural change.

This document defines how RoomRadar is organised as a Model-View-Controller application. It complements the [product specification](product-spec.md), the [API contract](api-contract.md), and the [implementation plan](implementation-plan.md); it does not add product scope. If a rule here conflicts with a confirmed requirement, the requirement wins and this document is corrected.

## Why MVC here

The final project must follow the MVC pattern, so every feature is built as the same three-part slice:

- a **Model** that owns data and the business rules around it,
- a **Controller** that turns a request into model calls and a response,
- a **View** that only presents the data it is given.

This keeps RoomRadar's hard rules (overlap rejection, `Asia/Manila` schedule window, role permissions, maintenance precedence, history recording) in one place instead of scattering them across pages. It also matches the team split: the backend lead owns Models, Services, and Controllers; the frontend lead owns Views; and `docs/api-contract.md` remains the agreed boundary between them.

## Layers and responsibilities

| Layer | Owns | Must not |
|---|---|---|
| **Model** | Entities, validation attributes, EF Core mapping, relationships, migrations. | Read HTTP requests, render output, know about routing. |
| **Service / domain rules** | Business rules and queries: status derivation, schedule window, overlap checks, approval transitions, history writes. | Render output or depend on `HttpContext`. |
| **Controller** | Receiving the request, validating `ModelState`, calling services, choosing the response (`View`, `NotFound`, redirect, status code), building the view model. | Contain EF queries, re-implement business rules, contain HTML markup. |
| **View (Razor)** | Rendering the typed view model: layout, partials, tag helpers, empty/error/workflow states. | Query the database, decide permissions, compute business rules such as status or overlap. |
| **Routing and middleware** | Route pattern, HTTPS redirection, static assets, authorization, exception handling, DI registration in `Program.cs`. | Own feature rules that belong to the model or service. |

## Project layout

ASP.NET Core MVC conventions are used directly; there is no separate `routes/` or `public/` folder because `Program.cs` holds routing and `wwwroot/` holds public assets.

```text
Controllers/                HomeController, RoomsController
Data/                       AppDbContext, SeedData
  Migrations/               EF Core migrations
Models/                     Room, Schedule, ErrorViewModel
  ViewModels/               Page-specific view models (RoomCardViewModel, RoomDetailsViewModel)
Services/                   RoomAvailabilityService, RoomStatusRules
Views/                      Razor views
  Home/                     Index, Privacy
  Rooms/                    Index, Details
  Shared/                   _Layout, Error, validation partial
  _ViewImports.cshtml
  _ViewStart.cshtml
wwwroot/                    CSS, JS, Bootstrap/jQuery, favicon
tests/RoomRadar.Tests/      xUnit test project
Program.cs                  DI, middleware pipeline, conventional route
appsettings.json            Configuration, including DefaultConnection
RoomRadar.csproj            Project file and package references
RoomRadar.slnx              Solution tying the web app and tests together
Properties/launchSettings.json
```

Add folders only when their first real file is needed; do not create empty placeholders.

### Server-rendered versus client-rendered views

- **Server-rendered (current):** Razor views are returned by Controllers. This is the simplest way to demonstrate MVC and keeps the public room browser fast and indexable.
- **Client-rendered (not used):** If the team later approves a separate SPA or client components, the Views layer moves to that frontend and Controllers expose JSON through the routes in `docs/api-contract.md`. The layering rules still apply: no queries in components, no business rules duplicated on the client.

## Request lifecycle

1. **Routing** in `Program.cs` matches the conventional pattern `{controller=Home}/{action=Index}/{id?}`.
2. **Middleware** runs in pipeline order: HTTPS redirection, static assets, authorization, then endpoint execution. Authentication and role gates will attach here when built.
3. **Controller action** validates input and `ModelState`, then calls the service. It never trusts a role, professor ID, or beadle ID supplied by the browser; identity must come from the server-side session once authentication exists.
4. **Service/Model** applies business rules - time window, overlap, maintenance precedence, approval state, history entry - inside a transaction where writes are involved, and returns data or a typed failure.
5. **Controller** maps the outcome to a response: `View(viewModel)`, `NotFound()`, redirect, or an error status.
6. **Razor view** renders exactly the typed view model it is given.
7. **Errors** use the developer exception page locally and `/Home/Error` outside Development; internal details are never shown in production.

## Dependency rules

Allowed:

```text
Program.cs      -> controllers, services, DbContext, middleware
controllers     -> services, view models
services        -> DbContext, entities
views           -> view models, view helpers, layout partials
```

Forbidden:

- View querying `AppDbContext`, running a query, or checking a role.
- Controller writing EF queries or duplicating an overlap check "just in case".
- Service depending on `HttpContext` or controller types.
- Any layer trusting client-supplied authority (role, owner ID, approval flag).
- Feature logic living in middleware or `Program.cs`.

If a controller grows past request parsing and response selection, move the rule into a service. If a rule needs several entities, keep it in a service method - not in the view.

## Where each concern lives

| Concern | Home | Current state |
|---|---|---|
| Public room availability | `RoomAvailabilityService`, `RoomsController`, `Views/Rooms` | Implemented, backed by sample seed data. |
| Room status precedence and `Asia/Manila` boundaries | `RoomStatusRules` | Implemented with unit tests; boundary inclusivity still a product decision. |
| Authentication (email + password, then email code) | Middleware + auth service | Not built. |
| Role permissions | Middleware/authorization policy + service scoping | Not built. |
| Input validation | Controller (`ModelState`) + entity attributes | Available; no write forms yet. |
| Same-room overlap rejection | Service + database constraint | Not built; only the schedule read model exists. |
| Maintenance override of status | `RoomStatusRules` | Implemented for display; setting Broken/Unusable is not built. |
| Approval state transitions | Service | Not built. |
| History recording | Service, same transaction as the change | Not built. |
| Red maintenance alert and reschedule path | Controller supplies state; View presents it | Only the static Broken notice exists. |

## Naming conventions

| Artifact | Convention | Example |
|---|---|---|
| Entity | Singular PascalCase class | `Room`, `Schedule` |
| Controller | Plural noun + `Controller` | `RoomsController`, `HomeController` |
| Controller action | PascalCase verb or REST-ish name | `Index`, `Details`, `Create` |
| View | Folder = controller, file = action | `Views/Rooms/Index.cshtml` |
| Partial | Leading underscore in `Views/Shared` | `_Layout.cshtml` |
| View model | Page + `ViewModel` in `Models/ViewModels` | `RoomCardViewModel` |
| Route | Conventional pattern; no custom routes yet | `/Rooms/Details/1` |
| Migration | EF Core timestamped name | `InitialCreate` |
| Test | Mirrors the class under test | `RoomStatusRulesTests` |

## Reference feature slice: public room availability (FR-008–012)

| Layer | Artifact | Responsibility |
|---|---|---|
| Route | `Program.cs` | Conventional route resolves `GET /Rooms` and `GET /Rooms/Details/{id}`; no auth requirement. |
| Controller | `RoomsController.Index`, `.Details` | Fetch the room list/one room, return `View` or `NotFound`. |
| Service | `RoomAvailabilityService` | Query rooms and today's schedules, convert UTC to `Asia/Manila`, build view models. |
| Rules | `RoomStatusRules` | Maintenance precedence, status derivation, active-schedule lookup. |
| Model | `Room`, `Schedule`, `AppDbContext` | Persistence, relationships, unique room code, schedule index. |
| View | `Views/Rooms/Index.cshtml`, `Details.cshtml` | Status badges, in-session class details, weekly schedule, empty and maintenance states. |
| Data | `SeedData`, `Data/Migrations` | Sample inventory and weekly schedules, applied once on startup. |
| Tests | `tests/RoomRadar.Tests/RoomStatusRulesTests.cs` | Status precedence, start/end boundaries, other-day schedules. |

Each Must task in the [implementation plan](implementation-plan.md) should produce the same trace - route, controller, service/model, view - plus tests. The `FE-xxx` briefs describe the view/presentation half and the `BE-xxx` briefs describe the model/service/controller half; both sides meet at the same controller action and view model.

## Adding a feature

1. Read the `FE-`/`BE-` brief and the relevant product-spec lines; confirm unresolved decisions rather than guessing.
2. Agree the view model the controller will pass to the view (or the JSON shape in `docs/api-contract.md`).
3. Write the service/model methods and their rules first, with tests for the edge cases the brief names.
4. Add the action to the controller, validation, and the outcome mapping.
5. Build the view states: default, empty, loading (if client-rendered), validation error, permission denied, conflict, pending, rejection, success.
6. Add tests that exercise the rules and, once authentication exists, the denied paths.
7. Update the implementation plan status and record verification evidence; do not mark a task done on a mockup or stub.

## Current implementation status

- **Implemented:** standard MVC project setup, EF Core SQLite data layer with an initial migration, sample seed data, the public room list/detail flow, and unit tests for status rules.
- **Not implemented:** authentication, role authorization, schedule create/edit/delete, overlap enforcement, beadle proposals, approvals, history, and semester clearing.
- **Verification available:** `dotnet build`, `dotnet test` (8 passing rule tests), and manual/HTTP checks of the public pages. There are no integration or browser tests yet.

## Decisions still required

- Hosted database provider and connection configuration for anything beyond local SQLite.
- Authentication mechanism and session policy for the password-plus-email-code flow.
- Whether the service layer stays the home for cross-entity rules as more workflows are added.
- Schedule boundary inclusivity, which `RoomStatusRules` currently implements as start-inclusive and end-exclusive.
- Whether to add integration tests with `WebApplicationFactory` once write workflows exist.

Record the answers in the [project brief](project-brief.md) decision log when confirmed, and update this document so the setup stays accurate.
