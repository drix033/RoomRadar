# Work routing

Use this guide to find the right source of truth as the project grows. Update the paths when the repository structure is established.

| Work | Start here |
|---|---|
| Team responsibilities, handoffs, or document ownership | [Team guide](docs/team-guide.md) |
| Product purpose, audience, scope, or unresolved requirements | [Project brief](docs/project-brief.md) |
| Accepted product scope and acceptance criteria | [Product specification](docs/product-spec.md) and [requirements traceability](docs/requirements-traceability.md) |
| Design references, screen flows, visual direction, and UI states | [Design brief](docs/design-brief.md) |
| Task priority, status, owners, and dependencies | [Implementation plan](docs/implementation-plan.md) and its linked task briefs |
| Stack options for team discussion | [Technical options](docs/technical-options.md) |
| Repository-wide contribution expectations | [AGENTS.md](AGENTS.md) |
| Planning, implementation, and handoff workflow | [Playbook.md](Playbook.md) |
| Application behavior or architecture | Inspect the relevant source and its nearest `AGENTS.md`; document settled architecture when one exists |
| Setup, build, and verification | Use the repository's checked-in manifests and scripts; add instructions to README when confirmed |

## Keep guidance in the right place

- Put stable, cross-cutting repository rules in `AGENTS.md`.
- Put the current product context and open product decisions in `docs/project-brief.md` until dedicated specifications exist.
- Put repeatable collaboration steps in `Playbook.md`.
- Keep implementation-specific details beside the relevant code or in a focused technical document rather than duplicating them across guidance files.

If a task reveals a missing source of truth, create or update the smallest appropriate document and link it from README.
