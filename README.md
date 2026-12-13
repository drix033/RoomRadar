# RoomRadar

RoomRadar is a proposed web application for checking room availability and managing class schedules in the South Wing, 5th floor, Main Building, PUP Santa Mesa. The project proposal is the current functional scope reference; technical design and implementation details are still to be agreed.

Start with the [project brief](docs/project-brief.md) for the known scope and open questions, and the [four-person team guide](docs/team-guide.md) for role ownership and collaboration.

## Project documents

- [Project brief](docs/project-brief.md): known context, open questions, and decisions to confirm.
- [Team guide](docs/team-guide.md): responsibilities, handoffs, and a tidy home for project records.
- [Product specification](docs/product-spec.md): approved Must-first scope and unresolved behavior.
- [Requirements traceability](docs/requirements-traceability.md): FSD IDs, priorities, handoffs, and coverage gaps.
- [Design brief](docs/design-brief.md): design references, UI/UX direction, screen flows, and interaction states.
- [Implementation plan](docs/implementation-plan.md): priority, owner, status, and dependencies for each task.
- [Technical options](docs/technical-options.md): stack recommendation for team discussion; not selected.
- [Original FSD](docs/reference/Room-Radar-FSD-Project-Proposal.pdf): supplied proposal, preserved unchanged.
- [Contributor guidance](AGENTS.md): shared expectations for changes in this repository.
- [Agent routing](AGENT_ROUTING.md): where to look and how to approach different work.
- [Development playbook](Playbook.md): a lightweight workflow for planning, implementing, and handing off work.

## Current state

RoomRadar is an ASP.NET Core MVC application targeting .NET 11. The landing page is the public floor map, backed by the SQLite database through Entity Framework. Room status uses the current Asia/Manila time, and section classes appear on the weekday stored with each schedule. The allowed schedule window is 7:30 AM–9:00 PM. The 2026-12-13 layout review accepted the current screens. Next work fills the FE and BE tasks in the [implementation plan](docs/implementation-plan.md). Role dashboards for instructors, beadles, and utility staff still use in-memory placeholder workflows. Build with `dotnet build`. Run with `dotnet run`.
