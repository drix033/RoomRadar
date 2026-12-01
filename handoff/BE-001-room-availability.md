# BE-001: Room availability read model

**Status:** Proposed; pending team priority and API/data decisions. Derived from RoomRadar FSD v0.1.

## Outcome

Provide the public room browser with the in-scope room inventory, current status, and approved schedule details without requiring sign-in.

## Scope

- Define a read model for rooms and the schedule data needed by the public view.
- Derive Available or In Use from the applicable schedule and current time.
- Return professor, year/section, subject, and time range for an in-use room, subject to the agreed public-data policy.
- Apply the agreed Broken/Unusable maintenance-state precedence.

## Acceptance criteria to confirm

- The room inventory and initial data owner/source are confirmed.
- Timezone, schedule boundaries, granularity, and overlapping schedule behavior are specified.
- The team agrees what public room and professor-related fields may be returned.
- Status output is deterministic at class start/end boundaries and when a maintenance state is present.
- Response and error shapes are documented in the agreed API contract.

## Dependencies

- Confirmed room and schedule data source.
- Product decisions listed in the [project brief](../docs/project-brief.md).
- FE-001 consumer and shared API agreement.

## Handoff evidence

Record data assumptions, status-rule examples, and verification evidence in the implementation plan when work begins. No endpoint, framework, or database is prescribed because the repository has not selected a stack.
