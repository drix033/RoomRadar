# Development playbook

This playbook describes a lightweight workflow while RoomRadar's product and technical requirements are being established.

## 1. Understand the request

- Read the repository guidance and inspect relevant files.
- Identify the intended user, outcome, constraints, and acceptance criteria from confirmed project context.
- Separate proposal requirements, owner/team decisions, assumptions, and verified implementation. Record decisions and open questions in [the project brief](docs/project-brief.md); preserve source requirement IDs in the [traceability matrix](docs/requirements-traceability.md).

## 2. Plan the change

- Break the work into small, reviewable steps.
- Check whether existing architecture and conventions already answer implementation questions.
- Identify user-visible behavior, data handling, integrations, and failure cases affected by the change.

## 3. Implement and document

- Make the smallest coherent change that satisfies the agreed outcome.
- Follow local patterns and keep documentation in sync with behavior and setup.
- Avoid adding infrastructure, dependencies, or product behavior without a clear requirement.

## 4. Verify and hand off

- Use checks already defined by the project when available and appropriate.
- Summarize what changed, what was verified, and any remaining assumptions or follow-up decisions.
- Do not describe unrun checks as passing.

## Decisions

Record product decisions in `docs/project-brief.md` and use focused linked documents for detailed requirements, architecture, or API effects. Include decision status and context. Do not treat an open question or proposal as an approved requirement.
