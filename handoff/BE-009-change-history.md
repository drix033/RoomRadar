# BE-009: Schedule change history

**Status:** Placeholder; proposal-derived and pending confirmation.

## Feature

Record schedule changes and proposal decisions and provide the authorized history view.

## Acceptance placeholders

- [ ] Confirm retention and filtering requirements.
- [ ] Record actor, timestamp, affected schedule, old/new values, and rejected attempts; define any additional reason fields.
- [ ] Allow professor and utility access; deny student and beadle access.
- [ ] Keep history attributable and protected from unauthorized alteration.
- [ ] Define pagination/query shape in the API contract.

**Depends on:** BE-002, BE-003, BE-006, BE-007, BE-008, confirmed audit policy. History follows the workflows that produce events; those workflows do not depend on history.
