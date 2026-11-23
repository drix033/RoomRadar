# Repository guidance

These instructions apply throughout RoomRadar unless a more specific `AGENTS.md` in a subdirectory adds relevant guidance.

## Before making changes

- Read [README.md](README.md), [the project brief](docs/project-brief.md), and any relevant local guidance.
- Inspect the existing code and configuration before choosing an implementation or adding dependencies.
- Treat only owner-confirmed requirements as product decisions. Record new decisions in the project brief or an appropriate project document.
- If a requirement is unclear, make progress on independent work and call out the assumption in the handoff.

## Change quality

- Keep changes focused on the requested outcome and consistent with established patterns in the repository.
- Prefer clear, maintainable solutions over unnecessary abstraction or new dependencies.
- Do not add credentials, private keys, tokens, or real user data to the repository. Use environment variables and document required configuration without secret values.
- Update relevant documentation when behavior, setup, or project decisions change.
- Do not claim a check passed unless it was actually run; report checks that could not be run and why.

## Working with project instructions

- Follow applicable instructions in nested `AGENTS.md` files for the files being changed.
- Keep generated files and local-only artifacts out of commits unless the project explicitly requires them.
- Do not invent framework-specific commands; use scripts and tools defined by the repository.
